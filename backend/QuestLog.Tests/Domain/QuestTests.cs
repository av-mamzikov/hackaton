using QuestLog.Domain.Entities;
using Xunit;
using System;

namespace QuestLog.Tests.Domain
{
    public class QuestTests
    {
        private readonly Guid _testUserId = Guid.NewGuid();
        private readonly DateTime _testDate = DateTime.UtcNow;

        [Fact]
        public void Complete_WhenCalled_ShouldMarkQuestAsDone()
        {
            // Arrange
            var quest = new Quest 
            { 
                Id = Guid.NewGuid(),
                UserId = _testUserId,
                Title = "Test Quest",
                Status = QuestStatus.InProgress
            };
            
            // Act
            quest.Complete(_testDate);
            
            // Assert
            Assert.Equal(QuestStatus.Done, quest.Status);
            Assert.Equal(_testDate, quest.CompletedAt);
            Assert.True(quest.UpdatedAt >= _testDate);
        }

        [Fact]
        public void Complete_WhenAlreadyCompleted_ShouldNotChangeCompletionTime()
        {
            // Arrange
            var originalCompletionTime = _testDate.AddDays(-1);
            var quest = new Quest 
            { 
                Id = Guid.NewGuid(),
                UserId = _testUserId,
                Title = "Test Quest",
                Status = QuestStatus.Done,
                CompletedAt = originalCompletionTime
            };
            
            // Act
            quest.Complete(_testDate);
            
            // Assert
            Assert.Equal(originalCompletionTime, quest.CompletedAt);
        }

        [Theory]
        [InlineData(QuestWeight.Trivial, 10, 5)]
        [InlineData(QuestWeight.Easy, 20, 10)]
        [InlineData(QuestWeight.Medium, 30, 15)]
        [InlineData(QuestWeight.Hard, 50, 25)]
        [InlineData(QuestWeight.Epic, 80, 40)]
        public void CalculateReward_ShouldReturnCorrectValuesBasedOnWeight(
            QuestWeight weight, int expectedXp, int expectedGold)
        {
            // Arrange
            var quest = new Quest 
            { 
                Id = Guid.NewGuid(),
                UserId = _testUserId,
                Title = "Test Quest",
                Weight = weight
            };
            
            // Act
            var (xp, gold) = quest.CalculateReward();
            
            // Assert
            Assert.Equal(expectedXp, xp);
            Assert.Equal(expectedGold, gold);
        }

        [Fact]
        public void IsDeleted_WhenSet_ShouldNotAffectOtherProperties()
        {
            // Arrange
            var quest = new Quest 
            { 
                Id = Guid.NewGuid(),
                UserId = _testUserId,
                Title = "Test Quest",
                Description = "Test Description",
                Status = QuestStatus.InProgress,
                Weight = QuestWeight.Medium,
                DueDate = _testDate.AddDays(7)
            };
            
            // Act
            quest.IsDeleted = true;
            
            // Assert
            Assert.Equal("Test Quest", quest.Title);
            Assert.Equal("Test Description", quest.Description);
            Assert.Equal(QuestStatus.InProgress, quest.Status);
            Assert.Equal(QuestWeight.Medium, quest.Weight);
            Assert.Equal(_testDate.AddDays(7), quest.DueDate);
            Assert.True(quest.IsDeleted);
        }
    }
}
