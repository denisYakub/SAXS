using SAXS.Domain.Bases;

namespace SAXS.Domain.Interfaces
{
    /// <summary>
    /// Частица
    /// </summary>
    public interface IParticle
    {
        /// <summary>
        /// Пересекаются ли частицы
        /// </summary>
        /// <param name="particle"></param>
        /// <returns></returns>
        bool Intersect(ParticleBase particle);
    }
}
