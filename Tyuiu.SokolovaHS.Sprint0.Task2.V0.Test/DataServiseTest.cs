using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

using Tyuiu.SokolovaHS.Sprint0.Task2.V0.Lib;
namespace Tyuiu.SokolovaHS.Sprint0.Task2.V0.Test
{
    [TestClass]
    public class DataServiseTest
    {
        [TestMethod]
        public void CheckGetMessageValid()
        {
            var name = "Христина";
            var res = DataService.GetMessage(name);
            Assert.AreEqual("Привет, Христина", res);
        }
    }
}
