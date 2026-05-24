using JobPortal.Models;
using Xunit;

namespace JobPortal.Tests
{
    public class JobDescriptionViewModelTests
    {
        [Fact]
        public void PageSize_DefaultValue_IsSix()
        {
            var model = new JobDescriptionViewModel();
            Assert.Equal(6, model.PageSize);
        }

        [Fact]
        public void HasPreviousPage_WhenPageIsOne_ReturnsFalse()
        {
            var model = new JobDescriptionViewModel();
            model.CurrentPage = 1;
            Assert.False(model.HasPreviousPage);
        }

        [Fact]
        public void HasNextPage_WhenCurrentPageLessThanTotal_ReturnsTrue()
        {
            var model = new JobDescriptionViewModel();
            model.CurrentPage = 1;
            model.TotalPages = 3;
            Assert.True(model.HasNextPage);
        }

        [Fact]
        public void JobDescriptionList_InitializedEmpty_NotNull()
        {
            var model = new JobDescriptionViewModel();
            Assert.NotNull(model.JobDescriptionList);
            Assert.Empty(model.JobDescriptionList);
        }
    }
}