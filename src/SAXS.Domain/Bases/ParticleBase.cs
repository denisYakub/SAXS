using SAXS.Domain.Geometry;
using SAXS.Domain.Interfaces;

namespace SAXS.Domain.Bases
{
    /// <summary>
    /// Базовая частица
    /// </summary>
    public abstract class ParticleBase : IParticle
    {
        /// <summary>
        /// Радиус описанной сферы
        /// </summary>
        public abstract double OuterSphereRadius { get; }

        /// <summary>
        /// Радиус вписанной сферы
        /// </summary>
        public abstract double InnerSphereRadius { get; }

        /// <summary>
        /// Координаты центра частицы
        /// </summary>
        public Vector3 Position { get; set; }

        public ParticleBase(Vector3 position)
        {
            Position = position;
        }

        public bool Intersect(ParticleBase particle)
        {
            double distance = particle.Position.DistanceTo(Position);

            if (distance > particle.OuterSphereRadius + OuterSphereRadius)
                return false;

            if (distance + InnerSphereRadius <= particle.InnerSphereRadius || 
                distance + particle.InnerSphereRadius <= InnerSphereRadius)
                return true;

            return VerticesIntersect(particle) || particle.VerticesIntersect(this);
        }

        /// <summary>
        /// Прверка пересечения вершин
        /// </summary>
        /// <param name="particle"></param>
        /// <returns></returns>
        protected abstract bool VerticesIntersect(ParticleBase particle);
    }
}
