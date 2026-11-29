using System;
using SunShineUniversity.Domain.Entities;

namespace SunShineUniversity.Domain.DataStructures
{
    /// <summary>
    /// Demonstrates 2D Array structure for academic timetable organization.
    /// Represents 5 working days (Monday - Friday) across 8 scheduled lecture periods per day.
    /// </summary>
    public class WeeklyTimetableMatrix
    {
        public const int DaysPerWeek = 5;      // Mon = 0, Tue = 1, Wed = 2, Thu = 3, Fri = 4
        public const int PeriodsPerDay = 8;    // 08:00 to 16:00 (1 hour each)

        // 2D Array representing the scheduled matrix
        private readonly TimetableSlot?[,] _grid;

        public WeeklyTimetableMatrix()
        {
            _grid = new TimetableSlot?[DaysPerWeek, PeriodsPerDay];
        }

        /// <summary>
        /// Assigns a timetable slot into the 2D array matrix with bounds verification.
        /// </summary>
        public bool AssignSlot(int dayIndex, int periodIndex, TimetableSlot slot)
        {
            ArgumentNullException.ThrowIfNull(slot);

            if (dayIndex < 0 || dayIndex >= DaysPerWeek)
                throw new ArgumentOutOfRangeException(nameof(dayIndex), $"Day index must be between 0 and {DaysPerWeek - 1}.");

            if (periodIndex < 0 || periodIndex >= PeriodsPerDay)
                throw new ArgumentOutOfRangeException(nameof(periodIndex), $"Period index must be between 0 and {PeriodsPerDay - 1}.");

            if (_grid[dayIndex, periodIndex] != null)
                return false; // Slot already occupied (Conflict detected)

            _grid[dayIndex, periodIndex] = slot;
            return true;
        }

        public TimetableSlot? GetSlot(int dayIndex, int periodIndex)
        {
            if (dayIndex < 0 || dayIndex >= DaysPerWeek || periodIndex < 0 || periodIndex >= PeriodsPerDay)
                return null;

            return _grid[dayIndex, periodIndex];
        }

        public bool HasConflict(int dayIndex, int periodIndex)
        {
            if (dayIndex < 0 || dayIndex >= DaysPerWeek || periodIndex < 0 || periodIndex >= PeriodsPerDay)
                return false;

            return _grid[dayIndex, periodIndex] != null;
        }

        public TimetableSlot?[,] GetFullMatrix() => _grid;
    }
}
