using System;
using System.Collections.Generic;
using SunShineUniversity.Domain.Entities;

namespace SunShineUniversity.Domain.DataStructures
{
    /// <summary>
    /// Mandatory OOP Array Demonstration Component.
    /// Manages student course selection in memory using a fixed-capacity 1D array.
    /// Demonstrates Array initialization, traversal, bounds checking, and element manipulation.
    /// </summary>
    public class FixedCourseSelection
    {
        private const int MaxCapacity = 12;
        private readonly CourseOffering?[] _selectedCourses;
        private int _count;

        public FixedCourseSelection()
        {
            // Explicit Array Initialization of fixed size 12
            _selectedCourses = new CourseOffering?[MaxCapacity];
            _count = 0;
        }

        public int Capacity => MaxCapacity;
        public int Count => _count;
        public bool IsFull => _count >= MaxCapacity;
        public bool IsEmpty => _count == 0;

        /// <summary>
        /// Adds a CourseOffering to the first available array position.
        /// Demonstrates null checks, bounds checks, and duplicate detection.
        /// </summary>
        public bool Add(CourseOffering course)
        {
            ArgumentNullException.ThrowIfNull(course);

            if (IsFull)
            {
                throw new InvalidOperationException($"Cannot add course '{course.Course?.Code}': Course selection array has reached its maximum capacity of {MaxCapacity}.");
            }

            // Duplicate detection via array traversal
            for (int i = 0; i < MaxCapacity; i++)
            {
                if (_selectedCourses[i] != null && _selectedCourses[i]!.Id == course.Id)
                {
                    return false; // Already selected
                }
            }

            // Find first empty (null) slot in the array
            for (int i = 0; i < MaxCapacity; i++)
            {
                if (_selectedCourses[i] == null)
                {
                    _selectedCourses[i] = course;
                    _count++;
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Searches for a CourseOffering by Id using linear array traversal.
        /// </summary>
        public CourseOffering? Find(int courseOfferingId)
        {
            for (int i = 0; i < MaxCapacity; i++)
            {
                if (_selectedCourses[i] != null && _selectedCourses[i]!.Id == courseOfferingId)
                {
                    return _selectedCourses[i];
                }
            }
            return null;
        }

        /// <summary>
        /// Removes a CourseOffering by Id and compacts or clears the array position.
        /// </summary>
        public bool Remove(int courseOfferingId)
        {
            for (int i = 0; i < MaxCapacity; i++)
            {
                if (_selectedCourses[i] != null && _selectedCourses[i]!.Id == courseOfferingId)
                {
                    _selectedCourses[i] = null;
                    _count--;
                    CompactArray();
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Compacts the internal array so occupied positions are contiguous.
        /// </summary>
        private void CompactArray()
        {
            int writeIndex = 0;
            for (int readIndex = 0; readIndex < MaxCapacity; readIndex++)
            {
                if (_selectedCourses[readIndex] != null)
                {
                    if (writeIndex != readIndex)
                    {
                        _selectedCourses[writeIndex] = _selectedCourses[readIndex];
                        _selectedCourses[readIndex] = null;
                    }
                    writeIndex++;
                }
            }
        }

        /// <summary>
        /// Traverses all occupied positions and returns a clean array of non-null items.
        /// </summary>
        public CourseOffering[] GetSelectedCourses()
        {
            var result = new CourseOffering[_count];
            int index = 0;

            for (int i = 0; i < MaxCapacity; i++)
            {
                if (_selectedCourses[i] != null)
                {
                    result[index++] = _selectedCourses[i]!;
                }
            }

            return result;
        }

        /// <summary>
        /// Calculates total credits by traversing array elements.
        /// </summary>
        public int CalculateTotalCredits()
        {
            int total = 0;
            for (int i = 0; i < MaxCapacity; i++)
            {
                if (_selectedCourses[i]?.Course != null)
                {
                    total += _selectedCourses[i]!.Course!.Credits;
                }
            }
            return total;
        }

        /// <summary>
        /// Clears all slots in the array.
        /// </summary>
        public void Clear()
        {
            for (int i = 0; i < MaxCapacity; i++)
            {
                _selectedCourses[i] = null;
            }
            _count = 0;
        }
    }
}
