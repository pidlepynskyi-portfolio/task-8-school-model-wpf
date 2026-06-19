using SchoolModel.Entities;
using SchoolModel.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolModel.Tests
{
    [TestClass]
    public class TutorTest
    {
        [TestMethod]
        public void WhenConstructorParamIsNull_ShouldThrowArgumentNullException()
        {
            Assert.ThrowsException<ArgumentNullException>(() => new Tutor(null, null));
            Assert.ThrowsException<ArgumentNullException>(() => new Tutor(1, null));
            Assert.ThrowsException<ArgumentNullException>(() => new Tutor(null, new PersonName(new Name("name"), new Name("name"))));
        }

        [TestMethod]
        public void WhenConstructorParamIsNotValid_ShouldThrowArgumentNullException()
        {
            Assert.ThrowsException<ArgumentException>(() => new Tutor(0, new PersonName(new Name("name"), new Name("name"))));
            Assert.ThrowsException<ArgumentException>(() => new Tutor(-1, new PersonName(new Name("name"), new Name("name"))));
        }
    }
}
