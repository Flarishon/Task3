using Microsoft.VisualStudio.TestTools.UnitTesting;
using Task3;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3.Tests
{
    [TestClass()]
    public class LogicTests
    {
        [TestMethod()]
        public void percenageOfLettersTestWithZeroLetters()
        {
            string text = "123";
            string result = Logic.percenageOfLetters(text);

            Assert.AreEqual("Доля букв: 0%", result);
        }

        [TestMethod()]
        public void percentageOfLettersTest()
        {
            string text1 = "123gag123";
            string result1 = Logic.percenageOfLetters(text1);

            string text2 = "456qwe";
            string result2 = Logic.percenageOfLetters(text2);

            string text3 = "78qwerty";
            string result3 = Logic.percenageOfLetters(text2);

            Assert.AreEqual("Доля букв: 33,33%", result1);
            Assert.AreEqual("Доля букв: 50%", result2);
        }
    }
}