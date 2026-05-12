using EvVegiArakCLI;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace EvVegiArakCLI.Tests
{
    [TestClass]
    public class ArakTests
    {
        [TestMethod]
        public void MinHonapSorszam_Szeptember()
        {
            Arak a = new Arak("1;Teszt termék, kg;100;200;300;400");

            Assert.AreEqual(9, a.MinHonapSorszam());
        }

        [TestMethod]
        public void MinHonapSorszam_December()
        {
            Arak a = new Arak("2;Teszt termék, kg;400;300;200;100");

            Assert.AreEqual(12, a.MinHonapSorszam());
        }

        [TestMethod]
        public void MinHonapSorszam_Hibas()
        {
            Arak a = new Arak("3;Teszt termék, kg;100;200;300;400");

            Assert.AreNotEqual(12, a.MinHonapSorszam());
        }
    }
}
