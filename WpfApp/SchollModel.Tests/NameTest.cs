using SchoolModel.ValueObjects;

namespace SchoolModel.Tests
{
    [TestClass]
    public class NameTest
    {
        [TestMethod]
        public void WhenConstructorParamIsNull_ShouldThrowArgumentNullException()
        {
            Assert.ThrowsException<ArgumentNullException>(() => new Name(null));
        }

        [TestMethod]
        public void WhenConstructorParamIsEmpty_ShouldThrowArgumentNullException()
        {
            Assert.ThrowsException<ArgumentNullException>(() => new Name("  "));
        }
    }
}