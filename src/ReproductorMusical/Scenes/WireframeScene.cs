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
    /// Algoritmos demostrados: Mat4 (rotación, escala, traslación, perspectiva), transformaciones espaciales 3D a 2D.
    /// Funcionamiento: Muestra una figura geométrica 3D en el centro (cubo, esfera o toro) que gira continuamente.
    /// - Graves: Acercan o alejan la figura de la cámara (traslación en Z).
    /// - Agudos: Aceleran la velocidad de giro.
    /// - Golpes (Beat): Hacen que la figura agrande su escala de golpe (latido) y cambie de forma cíclicamente (cubo -> esfera -> toro).
    /// - Silencio: La figura gira suavemente a velocidad constante.
    /// Rendimiento: Las matrices se combinan una sola vez por cuadro, los cálculos evitan asignaciones (new) en Update/Render,
    /// y las aristas se dibujan solo si ambos extremos proyectan válidamente en pantalla.
    /// </summary>
    public sealed class WireframeScene : IScene
    {
        public string Name => "S7 · Wireframe 3D";
        public string Algorithms => "Mat4 (Rotación/Escala/Traslación) · Proyección Perspectiva · Mallas Wireframe";

        private SceneContext _ctx = null!;

        // Estructura para almacenar una malla 3D (vértices y aristas por pares de índices)
        private class MeshData
        {
            public Vec3[] Vertices { get; set; } = Array.Empty<Vec3>();
            public (int i1, int i2)[] Edges { get; set; } = Array.Empty<(int, int)>();
        }

        private MeshData[] _shapes = null!;
        private int _currentShapeIndex = 0;

        // Estado de animación y audio
        private float _angleX;
        private float _angleY;
        private float _beatScalePulse;
        private float _zOffset = 4.0f;
        private bool _wasBeat;
        private int _beatCount;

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

            // Crear las tres mallas una sola vez
            _shapes = new MeshData[]
            {
                CreateCube(),
                CreateSphere(8, 6),
                CreateTorus(12, 8, 1.2f, 0.4f)
            };

            // Determinar el tamaño máximo de vértices para dimensionar buffers auxiliares
            _maxVertices = 0;
            foreach (var shape in _shapes)
            {
                if (shape.Vertices.Length > _maxVertices)
                {
                    _maxVertices = shape.Vertices.Length;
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

            // Graves acercan o alejan la figura en Z
            float bassEffect = audio.Bass * _ctx.Sensitivity;
            _zOffset = 4.0f - (bassEffect * 1.2f);

            // Detección de golpes (beat) para latido y cambio de figura
            if (audio.BeatPulse > 0.5f && !_wasBeat)
            {
                _wasBeat = true;
                _beatScalePulse = 1.35f * (1.0f + 0.5f * _ctx.Sensitivity);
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
            int vertexCount = shape.Vertices.Length;

            // Calcular matriz de transformación combinada UNA SOLA VEZ por cuadro:
            // 1. Escala base y pulso por golpe
            float baseScale = 1.2f * _beatScalePulse;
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
            int edgeCount = edges.Length;

            for (int i = 0; i < edgeCount; i++)
            {
                var edge = edges[i];
                int i1 = edge.i1;
                int i2 = edge.i2;

                if (_projectedValid[i1] && _projectedValid[i2])
                {
                    // Obtener color de la paleta muestreando según posición de la arista o beat
                    float tColor = (float)i / edgeCount;
                    uint color = _ctx.Palette.Sample(tColor);
                    canvas.DrawLine(_projectedPoints[i1], _projectedPoints[i2], color);
                }
            }
        }

        // --- Generadores de Mallas 3D ---

        private static MeshData CreateCube()
        {
            var vertices = new Vec3[]
            {
                new Vec3(-1, -1, -1), // 0
                new Vec3( 1, -1, -1), // 1
                new Vec3( 1,  1, -1), // 2
                new Vec3(-1,  1, -1), // 3
                new Vec3(-1, -1,  1), // 4
                new Vec3( 1, -1,  1), // 5
                new Vec3( 1,  1,  1), // 6
                new Vec3(-1,  1,  1)  // 7
            };

            var edges = new (int, int)[]
            {
                (0,1), (1,2), (2,3), (3,0), // Cara trasera
                (4,5), (5,6), (6,7), (7,4), // Cara delantera
                (0,4), (1,5), (2,6), (3,7)  // Conexiones
            };

            return new MeshData { Vertices = vertices, Edges = edges };
        }

        private static MeshData CreateSphere(int stacks, int slices)
        {
            var vertexList = new List<Vec3>();
            float radius = 1.0f;

            for (int i = 0; i <= stacks; i++)
            {
                float phi = (float)(i * Math.PI / stacks);
                float sinPhi = (float)Math.Sin(phi);
                float cosPhi = (float)Math.Cos(phi);

                for (int j = 0; j < slices; j++)
                {
                    float theta = (float)(j * 2.0 * Math.PI / slices);
                    float x = radius * sinPhi * (float)Math.Cos(theta);
                    float y = radius * cosPhi;
                    float z = radius * sinPhi * (float)Math.Sin(theta);

                    vertexList.Add(new Vec3(x, y, z));
                }
            }

            var edgeList = new List<(int, int)>();
            for (int i = 0; i < stacks; i++)
            {
                for (int j = 0; j < slices; j++)
                {
                    int nextJ = (j + 1) % slices;
                    int curr = i * slices + j;
                    int next = i * slices + nextJ;
                    int below = (i + 1) * slices + j;
                    int belowNext = (i + 1) * slices + nextJ;

                    // Línea horizontal
                    edgeList.Add((curr, next));
                    // Línea vertical
                    if (i < stacks - 1)
                    {
                        edgeList.Add((curr, below));
                    }
                }
            }

            return new MeshData { Vertices = vertexList.ToArray(), Edges = edgeList.ToArray() };
        }

        private static MeshData CreateTorus(int majorSegments, int minorSegments, float majorRadius, float minorRadius)
        {
            var vertexList = new List<Vec3>();
            var edgeList = new List<(int, int)>();

            for (int i = 0; i < majorSegments; i++)
            {
                float u = (float)(i * 2.0 * Math.PI / majorSegments);
                float cosU = (float)Math.Cos(u);
                float sinU = (float)Math.Sin(u);

                for (int j = 0; j < minorSegments; j++)
                {
                    float v = (float)(j * 2.0 * Math.PI / minorSegments);
                    float cosV = (float)Math.Cos(v);
                    float sinV = (float)Math.Sin(v);

                    float x = (majorRadius + minorRadius * cosV) * cosU;
                    float y = minorRadius * sinV;
                    float z = (majorRadius + minorRadius * cosV) * sinU;

                    vertexList.Add(new Vec3(x, y, z));
                }
            }

            for (int i = 0; i < majorSegments; i++)
            {
                int nextI = (i + 1) % majorSegments;
                for (int j = 0; j < minorSegments; j++)
                {
                    int nextJ = (j + 1) % minorSegments;

                    int current = i * minorSegments + j;
                    int right = nextI * minorSegments + j;
                    int down = i * minorSegments + nextJ;

                    edgeList.Add((current, right));
                    edgeList.Add((current, down));
                }
            }

            return new MeshData { Vertices = vertexList.ToArray(), Edges = edgeList.ToArray() };
        }
    }
}
