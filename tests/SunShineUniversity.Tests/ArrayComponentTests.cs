using System;
using Xunit;
using SunShineUniversity.Domain.DataStructures;
using SunShineUniversity.Domain.Entities;

namespace SunShineUniversity.Tests
{
    /// <summary>
    /// Comprehensive unit tests verifying the Object-Oriented Programming (OOP)
    /// concept of ARRAYS:
    /// 1. FixedCourseSelection: 1D fixed-length array data structure managing student course basket
    ///    with boundary validation, linear search, capacity enforcement, and array compaction.
    /// 2. WeeklyTimetableMatrix: 2D array matrix (5 days x 8 periods) modeling the weekly timetable grid
    ///    with coordinate-based conflict detection.
    /// </summary>
    public class ArrayComponentTests
    {
        #region 1D Array Tests (FixedCourseSelection)

        [Fact]
        public void FixedCourseSelection_InitializesWithEmptyFixedCapacity()
        {
            // Arrange & Act
            var basket = new FixedCourseSelection();

            // Assert
            Assert.Equal(0, basket.Count);
            Assert.Equal(12, basket.Capacity);
            Assert.False(basket.IsFull);
            Assert.True(basket.IsEmpty);
            Assert.Empty(basket.GetSelectedCourses());
        }

        [Fact]
        public void FixedCourseSelection_AddsItems_AndMaintainsAccurateCount()
        {
            // Arrange
            var basket = new FixedCourseSelection();
            var offering1 = new CourseOffering { Id = 101, Course = new Course { Code = "CS101", Credits = 4 } };
            var offering2 = new CourseOffering { Id = 102, Course = new Course { Code = "CS102", Credits = 3 } };

            // Act
            bool added1 = basket.Add(offering1);
            bool added2 = basket.Add(offering2);

            // Assert
            Assert.True(added1);
            Assert.True(added2);
            Assert.Equal(2, basket.Count);
            Assert.NotNull(basket.Find(101));
            Assert.NotNull(basket.Find(102));
            Assert.Null(basket.Find(999));
            Assert.Equal(7, basket.CalculateTotalCredits());
        }

        [Fact]
        public void FixedCourseSelection_PreventsDuplicateCourseAdditions()
        {
            // Arrange
            var basket = new FixedCourseSelection();
            var offering = new CourseOffering { Id = 101, Course = new Course { Code = "CS101" } };

            // Act
            bool firstAdd = basket.Add(offering);
            bool duplicateAdd = basket.Add(offering);

            // Assert
            Assert.True(firstAdd);
            Assert.False(duplicateAdd, "Duplicate offering should return false and not be added again.");
            Assert.Equal(1, basket.Count);
        }

        [Fact]
        public void FixedCourseSelection_EnforcesMaximumArrayCapacityOf12()
        {
            // Arrange
            var basket = new FixedCourseSelection();
            for (int i = 1; i <= 12; i++)
            {
                basket.Add(new CourseOffering { Id = i, Course = new Course { Code = $"CRS{i}", Credits = 3 } });
            }

            // Assert capacity is maxed
            Assert.Equal(12, basket.Count);
            Assert.True(basket.IsFull);

            // Act & Assert: Attempting to add a 13th course must throw InvalidOperationException
            var overflowOffering = new CourseOffering { Id = 13, Course = new Course { Code = "CRS13" } };
            var ex = Assert.Throws<InvalidOperationException>(() => basket.Add(overflowOffering));
            Assert.Contains("maximum capacity of 12", ex.Message);
        }

        [Fact]
        public void FixedCourseSelection_RemovesItem_AndPerformsArrayCompaction()
        {
            // Arrange: Add 4 elements at indices 0, 1, 2, 3
            var basket = new FixedCourseSelection();
            var o1 = new CourseOffering { Id = 10, Course = new Course { Code = "CS10", Credits = 3 } };
            var o2 = new CourseOffering { Id = 20, Course = new Course { Code = "CS20", Credits = 4 } };
            var o3 = new CourseOffering { Id = 30, Course = new Course { Code = "CS30", Credits = 3 } };
            var o4 = new CourseOffering { Id = 40, Course = new Course { Code = "CS40", Credits = 3 } };

            basket.Add(o1);
            basket.Add(o2);
            basket.Add(o3);
            basket.Add(o4);

            Assert.Equal(4, basket.Count);

            // Act: Remove the 2nd item (Id = 20)
            bool removed = basket.Remove(20);

            // Assert
            Assert.True(removed);
            Assert.Equal(3, basket.Count);
            Assert.Null(basket.Find(20));

            // Verify array compaction:
            var compactedList = basket.GetSelectedCourses();
            Assert.Equal(3, compactedList.Length);
            Assert.Equal(10, compactedList[0].Id);
            Assert.Equal(30, compactedList[1].Id); // Shifted left!
            Assert.Equal(40, compactedList[2].Id); // Shifted left!
        }

        [Fact]
        public void FixedCourseSelection_LinearSearch_FindsCorrectOffering()
        {
            // Arrange
            var basket = new FixedCourseSelection();
            var target = new CourseOffering { Id = 250, Course = new Course { Code = "CS250", Title = "Databases" } };
            basket.Add(new CourseOffering { Id = 100 });
            basket.Add(target);
            basket.Add(new CourseOffering { Id = 300 });

            // Act
            var found = basket.Find(250);
            var notFound = basket.Find(999);

            // Assert
            Assert.NotNull(found);
            Assert.Equal("CS250", found?.Course?.Code);
            Assert.Null(notFound);
        }

        [Fact]
        public void FixedCourseSelection_Clear_ResetsAllElements()
        {
            // Arrange
            var basket = new FixedCourseSelection();
            basket.Add(new CourseOffering { Id = 1, Course = new Course { Credits = 4 } });
            basket.Add(new CourseOffering { Id = 2, Course = new Course { Credits = 3 } });
            Assert.Equal(2, basket.Count);

            // Act
            basket.Clear();

            // Assert
            Assert.Equal(0, basket.Count);
            Assert.True(basket.IsEmpty);
            Assert.Empty(basket.GetSelectedCourses());
            Assert.Equal(0, basket.CalculateTotalCredits());
        }

        #endregion

        #region 2D Array Tests (WeeklyTimetableMatrix)

        [Fact]
        public void WeeklyTimetableMatrix_Initializes5x8Grid()
        {
            // Arrange & Act
            var matrix = new WeeklyTimetableMatrix();

            // Assert
            Assert.Equal(5, WeeklyTimetableMatrix.DaysPerWeek);
            Assert.Equal(8, WeeklyTimetableMatrix.PeriodsPerDay);
            Assert.False(matrix.HasConflict(0, 0));
        }

        [Fact]
        public void WeeklyTimetableMatrix_AssignsAndRetrievesSlotAtCoordinates()
        {
            // Arrange
            var matrix = new WeeklyTimetableMatrix();
            var slot = new TimetableSlot
            {
                Id = 1,
                DayOfWeek = DayOfWeek.Monday,
                StartTime = new TimeSpan(9, 0, 0),
                EndTime = new TimeSpan(10, 0, 0),
                Classroom = "Lecture Hall Alpha"
            };

            // Act: Day 0 (Monday), Period 1 (09:00 - 10:00)
            bool placed = matrix.AssignSlot(dayIndex: 0, periodIndex: 1, slot);

            // Assert
            Assert.True(placed);
            Assert.True(matrix.HasConflict(0, 1));
            Assert.Equal(slot, matrix.GetSlot(0, 1));
            Assert.Equal("Lecture Hall Alpha", matrix.GetSlot(0, 1)?.Classroom);
        }

        [Fact]
        public void WeeklyTimetableMatrix_DetectsConflict_WhenSlotAlreadyOccupied()
        {
            // Arrange
            var matrix = new WeeklyTimetableMatrix();
            var slot1 = new TimetableSlot { Id = 1, Classroom = "Lab 101" };
            var slot2 = new TimetableSlot { Id = 2, Classroom = "Lab 102" };

            // Act: Place slot1 at Wednesday (index 2), Period 3
            bool firstPlacement = matrix.AssignSlot(2, 3, slot1);
            bool secondPlacement = matrix.AssignSlot(2, 3, slot2); // Attempt collision

            // Assert
            Assert.True(firstPlacement);
            Assert.False(secondPlacement, "Collision must prevent second assignment into occupied slot.");
            Assert.Equal(slot1, matrix.GetSlot(2, 3));
        }

        [Fact]
        public void WeeklyTimetableMatrix_ThrowsOnOutOfBoundsIndices()
        {
            // Arrange
            var matrix = new WeeklyTimetableMatrix();
            var slot = new TimetableSlot { Id = 1 };

            // Act & Assert
            // Day 5 is out of bounds (valid: 0 to 4)
            Assert.Throws<ArgumentOutOfRangeException>(() => matrix.AssignSlot(5, 0, slot));
            // Period 8 is out of bounds (valid: 0 to 7)
            Assert.Throws<ArgumentOutOfRangeException>(() => matrix.AssignSlot(0, 8, slot));
            // Negative index
            Assert.Throws<ArgumentOutOfRangeException>(() => matrix.AssignSlot(-1, 2, slot));
        }

        #endregion
    }
}
