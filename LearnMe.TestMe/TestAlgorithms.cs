using LearnMe.HepMe;

namespace LearnMe.TestMe
{
    public class TestAlgorithm
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void TestSingleDividend_NonProfitable()
        {
            var myTestResult = AlgorithmHelper.IsDividendsProfitable(new DefineMe.DivendStakeSetup()
            {
                DividendStakeList = new List<DefineMe.DividendStake>()
                {
                    new DefineMe.DividendStake()
                    {
                         DividendID = 1,
                          DividendAmount = 0.7
                    }
                },
                ProfitabilityType = DefineMe.ProfitabilityTypeEnum.None
            });
            Assert.That(myTestResult == null || !(myTestResult.DividendStakeList?.Count > 0) || myTestResult.ProfitabilityType == DefineMe.ProfitabilityTypeEnum.None);
        }

        [Test]
        public void TestSingleDividend_Profitable()
        {
            var myTestResult = AlgorithmHelper.IsDividendsProfitable(new DefineMe.DivendStakeSetup()
            {
                DividendStakeList = new List<DefineMe.DividendStake>()
                {
                    new DefineMe.DividendStake()
                    {
                         DividendID = 1,
                          DividendAmount = 1.1
                    }
                }
            });
            Assert.That(myTestResult != null && myTestResult.DividendStakeList?.Count == 1 && myTestResult.ProfitabilityType == DefineMe.ProfitabilityTypeEnum.Full);
        }

        [Test]
        public void TestPairedDividends_NonProfitable()
        {
            var myTestResult = AlgorithmHelper.IsDividendsProfitable(new DefineMe.DivendStakeSetup()
            {
                DividendStakeList = new List<DefineMe.DividendStake>()
                {
                    new DefineMe.DividendStake()
                    {
                         DividendID = 1,
                          DividendAmount = 9d
                    },
                    new DefineMe.DividendStake()
                    {
                         DividendID = 2,
                          DividendAmount = 1.12d
                    }
                }
            });
            Assert.That(myTestResult == null || !(myTestResult.DividendStakeList?.Count > 0) || myTestResult.ProfitabilityType == DefineMe.ProfitabilityTypeEnum.None);
        }

        [Test]
        public void TestPairedDividends_Profitable()
        {
            var myTestResult = AlgorithmHelper.IsDividendsProfitable(new DefineMe.DivendStakeSetup()
            {
                DividendStakeList = new List<DefineMe.DividendStake>()
                {
                    new DefineMe.DividendStake()
                    {
                         DividendID = 1,
                          DividendAmount = 9d
                    },
                    new DefineMe.DividendStake()
                    {
                         DividendID = 2,
                          DividendAmount = 1.13d
                    }
                }
            });
            Assert.That(myTestResult != null && myTestResult.DividendStakeList?.Count == 2 && myTestResult.ProfitabilityType == DefineMe.ProfitabilityTypeEnum.Full);
        }

        [Test]
        public void TestMultipleDividends_NonProfitable()
        {
            var myTestResult = AlgorithmHelper.IsDividendsProfitable(new DefineMe.DivendStakeSetup()
            {
                DividendStakeList = new List<DefineMe.DividendStake>()
                {
                    new DefineMe.DividendStake()
                    {
                         DividendID = 1,
                          DividendAmount = 3.8d
                    },
                    new DefineMe.DividendStake()
                    {
                         DividendID = 2,
                          DividendAmount = 4.1d
                    },
                    new DefineMe.DividendStake()
                    {
                         DividendID = 3,
                          DividendAmount = 4.3d
                    },
                    new DefineMe.DividendStake()
                    {
                         DividendID = 4,
                          DividendAmount = 3.5d
                    }
                }
            });
            Assert.That(myTestResult == null || !(myTestResult.DividendStakeList?.Count > 0) || myTestResult.ProfitabilityType == DefineMe.ProfitabilityTypeEnum.None);
        }


        [Test]
        public void TestMultipleDividends_Profitable()
        {
            var myTestResult = AlgorithmHelper.IsDividendsProfitable(new DefineMe.DivendStakeSetup()
            {
                DividendStakeList = new List<DefineMe.DividendStake>()
                {
                    new DefineMe.DividendStake()
                    {
                         DividendID = 1,
                          DividendAmount = 4.8d
                    },
                    new DefineMe.DividendStake()
                    {
                         DividendID = 2,
                          DividendAmount = 4.1d
                    },
                    new DefineMe.DividendStake()
                    {
                         DividendID = 3,
                          DividendAmount = 4.3d
                    },
                    new DefineMe.DividendStake()
                    {
                         DividendID = 4,
                          DividendAmount = 3.5d
                    }
                }
            });
            Assert.That(myTestResult != null && myTestResult.DividendStakeList?.Count == 4 && myTestResult.ProfitabilityType == DefineMe.ProfitabilityTypeEnum.Full);
        }


    }
}