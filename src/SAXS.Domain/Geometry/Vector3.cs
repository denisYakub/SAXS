namespace SAXS.Domain.Geometry
{
    /// <summary>
    /// Представляет трёхмерный вектор
    /// </summary>
    public readonly record struct Vector3(double X, double Y, double Z)
    {
        /// <summary>
        /// Возвращает длину вектора.
        /// </summary>
        public double Length =>
            Math.Sqrt(X * X + Y * Y + Z * Z);

        /// <summary>
        /// Вычисляет расстояние до другого вектора.
        /// </summary>
        public double DistanceTo(Vector3 other)
        {
            return (this - other).Length;
        }

        /// <summary>
        /// Вычисляет скалярное произведение.
        /// </summary>
        public double Dot(Vector3 other)
        {
            return X * other.X + Y * other.Y + Z * other.Z;
        }

        /// <summary>
        /// Вычисляет векторное произведение.
        /// </summary>
        public Vector3 Cross(Vector3 other)
        {
            return new Vector3(
                Y * other.Z - Z * other.Y,
                Z * other.X - X * other.Z,
                X * other.Y - Y * other.X);
        }

        public static Vector3 operator +(Vector3 a, Vector3 b) =>
            new(a.X + b.X, a.Y + b.Y, a.Z + b.Z);

        public static Vector3 operator -(Vector3 a, Vector3 b) =>
            new(a.X - b.X, a.Y - b.Y, a.Z - b.Z);

        public static Vector3 operator *(Vector3 vector, double scalar) =>
            new(vector.X * scalar, vector.Y * scalar, vector.Z * scalar);
    }
}
