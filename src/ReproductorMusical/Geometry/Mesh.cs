namespace ReproductorMusical.Geometry;

/// <summary>
/// Modelo wireframe: lista de vértices 3D y aristas (pares de índices de vértices).
/// </summary>
public sealed class Mesh
{
    public List<Vec3> Vertices { get; } = new();
    public List<(int A, int B)> Edges { get; } = new();

    /// <summary>
    /// Genera un cubo wireframe centrado en el origen con 8 vértices en (±0.5, ±0.5, ±0.5) y 12 aristas.
    /// Se usa en la escena S7 (Wireframe 3D).
    /// </summary>
    /// <returns>Malla del cubo con 8 vértices y 12 aristas.</returns>
    public static Mesh Cube()
    {
        var mesh = new Mesh();
        
        // 8 vértices del cubo: combinaciones de ±0.5
        // 0: (-0.5, -0.5, -0.5), 1: (0.5, -0.5, -0.5), 2: (0.5, 0.5, -0.5), 3: (-0.5, 0.5, -0.5)
        // 4: (-0.5, -0.5,  0.5), 5: (0.5, -0.5,  0.5), 6: (0.5, 0.5,  0.5), 7: (-0.5, 0.5,  0.5)
        for (int z = 0; z < 2; z++)
        {
            float zVal = (z == 0) ? -0.5f : 0.5f;
            for (int y = 0; y < 2; y++)
            {
                float yVal = (y == 0) ? -0.5f : 0.5f;
                for (int x = 0; x < 2; x++)
                {
                    float xVal = (x == 0) ? -0.5f : 0.5f;
                    mesh.Vertices.Add(new Vec3(xVal, yVal, zVal));
                }
            }
        }

        // 12 aristas uniendo los vértices sin duplicados ni aristas a sí mismo
        // Tapa inferior (z = 0): 0-1, 1-3, 3-2, 2-0 (orden correcto de índice: 0,1,2,3 -> (0,1), (1,3) -> en realidad por índices binarios:)
        // Vértices ordenados por índice binario (x + 2*y + 4*z):
        // 0: (0,0,0) -> (-0.5, -0.5, -0.5)
        // 1: (1,0,0) -> ( 0.5, -0.5, -0.5)
        // 2: (0,1,0) -> (-0.5,  0.5, -0.5)
        // 3: (1,1,0) -> ( 0.5,  0.5, -0.5)
        // 4: (0,0,1) -> (-0.5, -0.5,  0.5)
        // 5: (1,0,1) -> ( 0.5, -0.5,  0.5)
        // 6: (0,1,1) -> (-0.5,  0.5,  0.5)
        // 7: (1,1,1) -> ( 0.5,  0.5,  0.5)

        // Aristas de la cara inferior (z = -0.5): 0-1, 1-3, 3-2, 2-0
        mesh.Edges.Add((0, 1));
        mesh.Edges.Add((1, 3));
        mesh.Edges.Add((3, 2));
        mesh.Edges.Add((2, 0));

        // Aristas de la cara superior (z = 0.5): 4-5, 5-7, 7-6, 6-4
        mesh.Edges.Add((4, 5));
        mesh.Edges.Add((5, 7));
        mesh.Edges.Add((7, 6));
        mesh.Edges.Add((6, 4));

        // Conexiones verticales entre inferior y superior: 0-4, 1-5, 2-6, 3-7
        mesh.Edges.Add((0, 4));
        mesh.Edges.Add((1, 5));
        mesh.Edges.Add((2, 6));
        mesh.Edges.Add((3, 7));

        return mesh;
    }

    /// <summary>
    /// Genera una esfera wireframe de radio 0.5 con eje en Y, compuesta por 2 polos,
    /// latitudes anillos y longitudes vértices por anillo. Se usa en la escena S7 (Wireframe 3D).
    /// </summary>
    /// <param name="latitudes">Número de anillos entre los polos (debe ser &gt;= 1).</param>
    /// <param name="longitudes">Número de vértices por anillo (debe ser &gt;= 3).</param>
    /// <returns>Malla de la esfera o malla vacía si los parámetros son inválidos.</returns>
    public static Mesh Sphere(int latitudes, int longitudes)
    {
        if (latitudes < 1 || longitudes < 3)
            return new Mesh();

        var mesh = new Mesh();
        float radius = 0.5f;

        // Polo norte (arriba, Y = +0.5)
        mesh.Vertices.Add(new Vec3(0f, radius, 0f));
        int northPoleIndex = 0;

        // Anillos de latitud (de arriba a abajo)
        // Hay 'latitudes' anillos. El ángulo phi va desde pi/(latitudes+1) hasta pi * latitudes/(latitudes+1)
        for (int i = 1; i <= latitudes; i++)
        {
            float phi = MathF.PI * i / (latitudes + 1);
            float y = radius * MathF.Cos(phi);
            float ringRadius = radius * MathF.Sin(phi);

            for (int j = 0; j < longitudes; j++)
            {
                float theta = 2f * MathF.PI * j / longitudes;
                float x = ringRadius * MathF.Cos(theta);
                float z = ringRadius * MathF.Sin(theta);
                mesh.Vertices.Add(new Vec3(x, y, z));
            }
        }

        // Polo sur (abajo, Y = -0.5)
        mesh.Vertices.Add(new Vec3(0f, -radius, 0f));
        int southPoleIndex = mesh.Vertices.Count - 1;

        // Aristas:
        // 1. Unir polo norte con el primer anillo
        for (int j = 0; j < longitudes; j++)
        {
            int ringVertex = 1 + j; // el primer anillo empieza en el índice 1
            mesh.Edges.Add((northPoleIndex, ringVertex));
        }

        // 2. Anillos y meridianos entre anillos consecutivos
        for (int i = 0; i < latitudes; i++)
        {
            int currentRingStart = 1 + i * longitudes;
            int nextRingStart = 1 + (i + 1) * longitudes;

            for (int j = 0; j < longitudes; j++)
            {
                int currentCurr = currentRingStart + j;
                int currentNext = currentRingStart + (j + 1) % longitudes; // anillo cerrado

                int nextCurr = nextRingStart + j;

                // Arista horizontal en el anillo actual
                mesh.Edges.Add((currentCurr, currentNext));

                // Arista vertical (meridiano) hacia el siguiente anillo
                mesh.Edges.Add((currentCurr, nextCurr));
            }
        }

        // 3. Unir polo sur con el último anillo
        int lastRingStart = 1 + (latitudes - 1) * longitudes;
        for (int j = 0; j < longitudes; j++)
        {
            int ringVertex = lastRingStart + j;
            mesh.Edges.Add((ringVertex, southPoleIndex));
        }

        return mesh;
    }

    /// <summary>
    /// Genera un toro (dona) wireframe cuyo hueco sigue el eje Y, con rings anillos y sides lados por anillo.
    /// Se usa en la escena S7 (Wireframe 3D).
    /// </summary>
    /// <param name="majorRadius">Radio mayor del toro (distancia del centro al centro del tubo).</param>
    /// <param name="minorRadius">Radio menor del tubo.</param>
    /// <param name="rings">Número de secciones circulares a lo largo del recorrido principal (&gt;= 3).</param>
    /// <param name="sides">Número de vértices por sección transversal (&gt;= 3).</param>
    /// <returns>Malla del toro o malla vacía si los parámetros son inválidos.</returns>
    public static Mesh Torus(float majorRadius, float minorRadius, int rings, int sides)
    {
        if (rings < 3 || sides < 3)
            return new Mesh();

        var mesh = new Mesh();

        // Generar vértices: anillos * sides
        for (int i = 0; i < rings; i++)
        {
            float phi = 2f * MathF.PI * i / rings; // ángulo alrededor del eje Y
            float cosPhi = MathF.Cos(phi);
            float sinPhi = MathF.Sin(phi);

            for (int j = 0; j < sides; j++)
            {
                float theta = 2f * MathF.PI * j / sides; // ángulo dentro de la sección transversal
                float cosTheta = MathF.Cos(theta);
                float sinTheta = MathF.Sin(theta);

                // Posición 3D: el tubo está en el plano XZ alrededor del eje Y
                float x = (majorRadius + minorRadius * cosTheta) * cosPhi;
                float y = minorRadius * sinTheta;
                float z = (majorRadius + minorRadius * cosTheta) * sinPhi;

                mesh.Vertices.Add(new Vec3(x, y, z));
            }
        }

        // Generar aristas:
        // Cada vértice se une al siguiente de su mismo anillo (cerrando el anillo)
        // y al mismo lado del anillo siguiente (cerrando el último anillo con el primero).
        for (int i = 0; i < rings; i++)
        {
            int nextRing = (i + 1) % rings;
            int currentRingStart = i * sides;
            int nextRingStart = nextRing * sides;

            for (int j = 0; j < sides; j++)
            {
                int nextSide = (j + 1) % sides;

                int currentCurr = currentRingStart + j;
                int currentNextSide = currentRingStart + nextSide;
                int nextCurr = nextRingStart + j;

                // Arista a lo largo del anillo (cerrando el círculo transversal)
                mesh.Edges.Add((currentCurr, currentNextSide));

                // Arista conectando con el siguiente anillo principal
                mesh.Edges.Add((currentCurr, nextCurr));
            }
        }

        return mesh;
    }

    /// <summary>
    /// Genera una malla plana (grid/terreno) de cols columnas y rows filas en el plano XZ (Y = 0),
    /// desde -0.5 hasta 0.5 en X y Z. Los vértices se ordenan fila por fila (índice = fila * cols + columna)
    /// para permitir deformar su altura Y fácilmente. Se usa en la escena S7 (Wireframe 3D).
    /// </summary>
    /// <param name="cols">Número de columnas de vértices (&gt;= 2).</param>
    /// <param name="rows">Número de filas de vértices (&gt;= 2).</param>
    /// <returns>Malla plana o malla vacía si los parámetros son inválidos.</returns>
    public static Mesh Grid(int cols, int rows)
    {
        if (cols < 2 || rows < 2)
            return new Mesh();

        var mesh = new Mesh();

        // Generar vértices fila por fila (Z de -0.5 a 0.5, X de -0.5 a 0.5)
        for (int r = 0; r < rows; r++)
        {
            float z = -0.5f + 1.0f * r / (rows - 1);
            for (int c = 0; c < cols; c++)
            {
                float x = -0.5f + 1.0f * c / (cols - 1);
                mesh.Vertices.Add(new Vec3(x, 0f, z));
            }
        }

        // Generar aristas horizontales y verticales
        // 1. Aristas horizontales (en cada fila, uniendo columnas consecutivas)
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols - 1; c++)
            {
                int current = r * cols + c;
                int right = r * cols + (c + 1);
                mesh.Edges.Add((current, right));
            }
        }

        // 2. Aristas verticales (en cada columna, uniendo filas consecutivas)
        for (int r = 0; r < rows - 1; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                int current = r * cols + c;
                int down = (r + 1) * cols + c;
                mesh.Edges.Add((current, down));
            }
        }

        return mesh;
    }
}
