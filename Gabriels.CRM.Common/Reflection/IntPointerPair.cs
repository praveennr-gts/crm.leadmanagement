using System;

namespace Gabriels.CMS.Serialization.Reflection
{
    /// <summary>
    /// Structure for holding pair of pointers
    /// </summary>
    public struct IntPointerPair : IEquatable<IntPointerPair>
    {
        private readonly IntPtr _first;
        private readonly IntPtr _second;
        private readonly Int32 _hash;

        /// <summary>
        /// Structure ctor.
        /// </summary>
        /// <param name="firstPtr">First int pointer.</param>
        /// <param name="secondPtr">Second int pointer.</param>
        public IntPointerPair(IntPtr firstPtr, IntPtr secondPtr)
        {
            _first = firstPtr;
            _second = secondPtr;
            _hash = firstPtr.GetHashCode() + secondPtr.GetHashCode();
        }

        /// <summary>
        /// Get hash code based on pointers.
        /// </summary>
        /// <returns></returns>
        public override Int32 GetHashCode()
        {
            return _hash;
        }

        /// <summary>
        /// Checks for equality.
        /// </summary>
        /// <param name="obj">Object to compare with.</param>
        /// <returns>True if the two <see cref="IntPointerPair"/> are equal.</returns>
        public override Boolean Equals(Object obj)
        {
            if (!(obj is IntPointerPair))
            {
                return false;
            }
            return Equals((IntPointerPair)obj);
        }

        /// <summary>
        /// Checks for equality.
        /// </summary>
        /// <param name="other">Object to compare with.</param>
        /// <returns>True if the two <see cref="IntPointerPair"/> are equal.</returns>
        public Boolean Equals(IntPointerPair other)
        {
            return (other._first == _first) && (other._second == _second);
        }

        public static Boolean operator ==(IntPointerPair obj1, IntPointerPair obj2)
        {
            return obj1.Equals(obj2);
        }
        
        public static Boolean operator !=(IntPointerPair obj1, IntPointerPair obj2)
        {
            return !obj1.Equals(obj2);
        }
    }
}