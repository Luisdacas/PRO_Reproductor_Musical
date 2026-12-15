using System;
using System.Collections.Generic;
using ReproductorMusical.Audio;
using ReproductorMusical.Geometry;
using ReproductorMusical.Render;
using ReproductorMusical.Theme;

namespace ReproductorMusical.Scenes
{
    /// <summary>
    /// Escena 7 (S7): Malla 3D en alambre (Wireframe) que rota y late al ritmo de la música.
    /// Algoritmos demostrados: Mat4 (rotación, escala, traslación, perspectiva), transformaciones espaciales 3D a 2D y uso de Mesh.cs.
    /// Funcionamiento: Muestra una figura geométrica 3D en el centro (cubo, esfera o toro generados con Mesh.cs) que gira continuamente.
    /// - Graves: Acercan o alejan la figura de la cámara mediante _zOffset dinámico.
    /// - Agudos y Golpes: Varían dinámicamente el nivel de color y los destellos con la paleta activa.
    /// - Golpes (Beat): Hacen que la figura agrande su escala de golpe (latido) y cambie de forma cíclicamente (cubo -> esfera -> toro).
    /// - Silencio: La figura gira suavemente a velocidad constante.
    /// Rendimiento: Las matrices se combinan una sola vez por cuadro, los cálculos evitan asignaciones (new) en Update/Render,
    /// y las aristas se dibujan solo si ambos extremos proyectan válidamente en pantalla.
    /// </summary>
    public sealed class WireframeScene : IScene
    {
        public string Name => "S7 · Wireframe 3D";
        public string Algorithms => "Mat4 (Rotación/Escala/Traslación) · Proyección Perspectiva · Mallas Wireframe (Mesh.cs)";

        private SceneContext _ctx = null!;

        private Mesh[] _shapes = null!;
        private int _currentShapeIndex = 0;

        // Estado de animación y audio
        private float _angleX;
        private float _angleY;
        private float _beatScalePulse;
        private float _zOffset = 4.0f;
        private bool _wasBeat;
        private int _beatCount;
        private float _colorLevel;
        private float _flash;

        // Arreglos reutilizables para proyecciones y estado (sin new en Render)
        private Vec2[] _projectedPoints = Array.Empty<Vec2>();
        private bool[] _projectedValid = Array.Empty<bool>();
        private int _maxVertices;

        public void Initialize(SceneContext ctx)
        {
            _ctx = ctx;
            _angleX = 0f;
            _angleY = 0f;
            _beatScalePulse = 1f;
            _beatCount = 0;

            // Crear las tres mallas usando Mesh.cs una sola vez
            _shapes = new Mesh[]
            {
                Mesh.Cube(),
                Mesh.Sphere(7, 12),
                Mesh.Torus(0.6f, 0.2f, 12, 8)
            };

            // Determinar el tamaño máximo de vértices para dimensionar buffers auxiliares
            _maxVertices = 0;
            foreach (var shape in _shapes)
            {
                if (shape.Vertices.Count > _maxVertices)
                {
                    _maxVertices = shape.Vertices.Count;
                }
            }

            _projectedPoints = new Vec2[_maxVertices];
            _projectedValid = new bool[_maxVertices];
        }

        public void Update(AudioFrame audio, float dt)
        {
            // Agudos aceleran el giro
            float trebleSpeedFactor = 1.0f + (audio.Treble * 2.5f * _ctx.Sensitivity);
            _angleX += 0.8f * dt * trebleSpeedFactor;
            _angleY += 1.2f * dt * trebleSpeedFactor;

            // Graves modifican el offset en Z con el límite solicitado
            float bassEffect = audio.Bass * _ctx.Sensitivity;
            _zOffset = MathF.Max(3.2f, 4.5f - bassEffect * 1.2f);

            // Niveles de color y flash según los agudos, golpes y sensibilidad
            _colorLevel = Math.Clamp(audio.Treble * _ctx.Sensitivity * 0.5f + audio.BeatPulse * 0.5f, 0f, 1f);
            _flash = audio.BeatPulse;

            // Detección de golpes (beat) para latido y cambio de figura
            if (audio.BeatPulse > 0.5f && !_wasBeat)
            {
                _wasBeat = true;
                _beatScalePulse = 1f + MathF.Min(0.35f, 0.25f * _ctx.Sensitivity);
                _beatCount++;

                // Cambiar de figura cada 4 golpes
                if (_beatCount % 4 == 0)
                {
                    _currentShapeIndex = (_currentShapeIndex + 1) % _shapes.Length;
                }
            }
            else if (audio.BeatPulse < 0.2f)
            {
                _wasBeat = false;
            }

            // El impulso de latido decae suavemente hacia 1.0
            _beatScalePulse += (1.0f - _beatScalePulse) * Math.Clamp(dt * 8.0f, 0f, 1f);
        }

        public void Render(Canvas canvas)
        {
            var shape = _shapes[_currentShapeIndex];
            int vertexCount = shape.Vertices.Count;

            // Calcular matriz de transformación combinada UNA SOLA VEZ por cuadro:
            // 1. Escala base (cambiada a 2.4f por el tamaño de las mallas) y pulso por golpe
            float baseScale = 2.4f * _beatScalePulse;
            var matScale = Mat4.Scale(baseScale, baseScale, baseScale);

            // 2. Rotaciones en X e Y
            var matRotX = Mat4.RotationX(_angleX);
            var matRotY = Mat4.RotationY(_angleY);
            var matRot = matRotY * matRotX;

            // 3. Traslación en Z (profundidad)
            var matTrans = Mat4.Translation(0f, 0f, _zOffset);

            // Matriz final combinada: Traslación * Rotación * Escala
            var worldMatrix = matTrans * matRot * matScale;

            // Parámetros de perspectiva
            float focalLength = 350f;
            var screenCenter = new Vec2(_ctx.Width / 2.0f, _ctx.Height / 2.0f);

            // Proyectar todos los vértices usando la matriz combinada (sin new en bucles)
            for (int i = 0; i < vertexCount; i++)
            {
                Vec3 vWorld = worldMatrix.Transform(shape.Vertices[i]);
                _projectedValid[i] = Projection.Perspective(vWorld, focalLength, screenCenter, out _projectedPoints[i]);
            }

            // Dibujar aristas
            var edges = shape.Edges;
            int edgeCount = edges.Count;

            for (int i = 0; i < edgeCount; i++)
            {
                var edge = edges[i];
                int i1 = edge.A;
                int i2 = edge.B;

                if (_projectedValid[i1] && _projectedValid[i2])
                {
                    // Color reactivo al audio y a la posición de la arista
                    float tColor = Math.Clamp(0.15f + 0.35f * i / edgeCount + 0.5f * _colorLevel, 0f, 1f);
                    uint color = _ctx.Palette.Sample(tColor);

                    // Aclarar con el flash de los golpes
                    if (_flash > 0.001f)
                    {
                        color = ColorUtil.Lerp(color, 0xFFFFFFFF, _flash * 0.5f);
                    }

                    canvas.DrawLine(_projectedPoints[i1], _projectedPoints[i2], color);
                }
            }
        }
    }
}
