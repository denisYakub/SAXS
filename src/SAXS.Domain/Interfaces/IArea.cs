using SAXS.Domain.Bases;

namespace SAXS.Domain.Interfaces
{
    /// <summary>
    /// Область
    /// </summary>
    public interface IArea
    {
        /// <summary>
        /// Внутри ли частица
        /// </summary>
        /// <param name="particle"></param>
        /// <returns></returns>
        bool Contains(ParticleBase particle);
    }
}
