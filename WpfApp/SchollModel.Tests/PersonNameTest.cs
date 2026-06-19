using SchoolModel.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolModel.Tests
{
    [TestClass]
    public class PersonNameTest
    {
        [TestMethod]
        public void WhenConstructorParamIsNull_ShouldThrowArgumentNullException()
        {
            Assert.ThrowsException<ArgumentNullException>(() => new PersonName(null, null));
            Assert.ThrowsException<ArgumentNullException>(() => new PersonName(null, new Name("name")));
            Assert.ThrowsException<ArgumentNullException>(() => new PersonName(new Name("name"), null));
        }

        [TestMethod]
        public void WhenConstructorParamIsEmpty_ShouldThrowArgumentNullException()
        {
            Assert.ThrowsException<ArgumentNullException>(() => new PersonName(new Name(" "), new Name(" ")));
            Assert.ThrowsException<ArgumentNullException>(() => new PersonName(new Name(" "), new Name("name")));
            Assert.ThrowsException<ArgumentNullException>(() => new PersonName(new Name("name"), new Name(" ")));
        }
    }
}
