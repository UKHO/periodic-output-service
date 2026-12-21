using FakeItEasy;
using FluentValidation;
using FluentValidation.TestHelper;
using UKHO.BESS.ConfigurationService.Validation;
using UKHO.PeriodicOutputService.Common.Models.Bess;

namespace UKHO.BESS.ConfigurationService.UnitTests.Validation
{
    [TestFixture]
    public class ConfigValidatorTests
    {
        private ConfigValidator configValidator;
        private ValidationContext<BessConfig> fakeContext;
        private const string ValidationMessageInvalidOrNullAttribute = "Attribute is missing or value is not provided";
        private const string ValidationMessageInvalidAcl = "AllowedUsers and AllowedUserGroups both attribute values are not provided. Either of them should be provided";

        [SetUp]
        public void Setup()
        {
            fakeContext = A.Fake<ValidationContext<BessConfig>>();
            configValidator = new ConfigValidator();
        }

        //Valid Config
        private static BessConfig GetBessConfig()
        {
            return new BessConfig
            {
                Name = "BES-1",
                ExchangeSetStandard = "S63",
                ExchangeSetLayout = "Standard",
                EncCellNames = new List<string> { "GB123456", "GB234567" },
                Frequency = "15 16 2 2 *",
                Type = "BASE",
                KeyFileType = "NONE",
                AllowedUsers = new List<string> { "User1", "User2" },
                AllowedUserGroups = new List<string> { "UG1", "UG2" },
                Tags = new List<Tag> { new() { Key = "key1", Value = "value1" }, new() { Key = "key2", Value = "value2" } },
                ReadMeSearchFilter = "ADDS",
                BatchExpiryInDays = 30,
                IsEnabled = "yes"
            };
        }

        [Test]
        public void WhenConfigContainsValidAttributes_ThenNoValidationErrorsAreFound()
        {
            BessConfig bessConfig = GetBessConfig();

            TestValidationResult<BessConfig> result = configValidator.TestValidate(bessConfig);
            Assert.That(result.Errors, Is.Empty);
        }

        [Test]
        [TestCase("s63", "base", "key_Text", "avcs", "yes")]
        [TestCase("s57", "change", "Permit_xml", "blank", "YeS")]
        [TestCase("s100", "base", "none", "query", "YES")]
        [TestCase("s57", "upDate", "noNe", "query", "YES")]
        public void WhenConfigContainsCaseInsensitiveValidAttributes_ThenNoValidationErrorsAreFound(string exchangeSetStandard, string type, string keyFileType, string readMeSearchFilter, string isEnabled)
        {
            BessConfig bessConfig = new()
            {
                Name = "BES-1",
                ExchangeSetStandard = exchangeSetStandard,
                ExchangeSetLayout = "Standard",
                EncCellNames = new List<string> { "GB123456", "GB234567", "GB*" },
                Frequency = "15 16 2 2 *",
                Type = type,
                KeyFileType = keyFileType,
                AllowedUsers = new List<string> { "User1", "User2" },
                //No Allowed Users Group
                Tags = new List<Tag> { new() { Key = "key1", Value = "value1" }, new() { Key = "key2", Value = "value2" } },
                ReadMeSearchFilter = readMeSearchFilter,
                BatchExpiryInDays = 1,
                IsEnabled = isEnabled
            };

            TestValidationResult<BessConfig> result = configValidator.TestValidate(bessConfig);
            Assert.That(result.Errors, Is.Empty);
        }

        [Test]
        [TestCase("Large", Description = "Valid ExchangeSetLayout: Large")]
        [TestCase("large", Description = "Valid ExchangeSetLayout (case-insensitive): large")]
        [TestCase("LARGE", Description = "Valid ExchangeSetLayout (case-insensitive): LARGE")]
        [TestCase("Standard", Description = "Valid ExchangeSetLayout: Standard")]
        [TestCase("standard", Description = "Valid ExchangeSetLayout (case-insensitive): standard")]
        [TestCase("STANDARD", Description = "Valid ExchangeSetLayout (case-insensitive): STANDARD")]
        [TestCase("", Description = "Empty ExchangeSetLayout is allowed")]
        [TestCase(null, Description = "Null ExchangeSetLayout is allowed")]
        public void WhenConfigContainsValidExchangeSetLayout_ThenNoValidationErrorsAreFound(string? exchangeSetLayout)
        {
            BessConfig bessConfig = GetBessConfig();
            bessConfig.ExchangeSetLayout = exchangeSetLayout;

            TestValidationResult<BessConfig> result = configValidator.TestValidate(bessConfig);
            Assert.That(result.Errors, Is.Empty);
        }

        [Test]
        [TestCase("big")]
        [TestCase("LARGE_")]
        [TestCase("123")]
        public void WhenConfigContainsInvalidExchangeSetLayout_ThenThrowValidationError(string exchangeSetLayout)
        {
            BessConfig bessConfig = GetBessConfig();
            bessConfig.ExchangeSetLayout = exchangeSetLayout;

            TestValidationResult<BessConfig> result = configValidator.TestValidate(bessConfig);

            result.ShouldHaveValidationErrorFor(x => x.ExchangeSetLayout)
                .WithErrorMessage("Attribute value is invalid. Expected value is either Large or Standard");
        }

        [Test]
        [TestCase("1")]
        public void WhenConfigContainsInvalidIsEnabledAttribute_ThenThrowValidationErrorForIsEnabledOnly(string isEnabled)
        {
            var bessConfig = new BessConfig
            {
                Name = null,
                ExchangeSetLayout = null,
                ExchangeSetStandard = null,
                EncCellNames = new List<string>(),
                Frequency = "",
                Type = "",
                KeyFileType = "",
                AllowedUsers = new List<string>(),
                AllowedUserGroups = new List<string>(),
                Tags = null,
                ReadMeSearchFilter = "",
                BatchExpiryInDays = 0,
                IsEnabled = isEnabled
            };

            TestValidationResult<BessConfig> result = configValidator.TestValidate(bessConfig);

            result.ShouldHaveValidationErrorFor(x => x.IsEnabled)
                .WithErrorMessage("Attribute is missing or value is not provided. Expected value is either Yes or No.");
        }

        [Test]
        public void WhenIsEnabledYesAndConfigContainsInvalidAttributes_ThenThrowValidationError()
        {
            var bessConfig = new BessConfig
            {
                Name = null,
                ExchangeSetLayout = "invalid",
                ExchangeSetStandard = null,
                EncCellNames = new List<string>(),
                Frequency = null,
                Type = null,
                KeyFileType = null,
                AllowedUsers = new List<string>(),
                AllowedUserGroups = new List<string>(),
                Tags = null,
                ReadMeSearchFilter = "",
                BatchExpiryInDays = 0,
                IsEnabled = "yes"
            };

            TestValidationResult<BessConfig> result = configValidator.TestValidate(bessConfig);

            result.ShouldHaveValidationErrorFor(x => x.Name)
                .WithErrorMessage(ValidationMessageInvalidOrNullAttribute);

            result.ShouldHaveValidationErrorFor(x => x.ExchangeSetStandard)
                .WithErrorMessage(ValidationMessageInvalidOrNullAttribute);

            result.ShouldHaveValidationErrorFor(x => x.EncCellNames)
                .WithErrorMessage(ValidationMessageInvalidOrNullAttribute);

            result.ShouldHaveValidationErrorFor(x => x.Frequency)
                .WithErrorMessage(ValidationMessageInvalidOrNullAttribute);

            result.ShouldHaveValidationErrorFor(x => x.Type)
                .WithErrorMessage(ValidationMessageInvalidOrNullAttribute);

            result.ShouldHaveValidationErrorFor(x => x.KeyFileType)
                .WithErrorMessage(ValidationMessageInvalidOrNullAttribute);

            result.ShouldHaveValidationErrorFor(x => x.AllowedUsers)
                .WithErrorMessage(ValidationMessageInvalidAcl);

            result.ShouldHaveValidationErrorFor(x => x.AllowedUserGroups)
                .WithErrorMessage(ValidationMessageInvalidAcl);

            result.ShouldHaveValidationErrorFor(x => x.Tags)
                .WithErrorMessage(ValidationMessageInvalidOrNullAttribute);

            result.ShouldHaveValidationErrorFor(x => x.ReadMeSearchFilter)
                .WithErrorMessage(ValidationMessageInvalidOrNullAttribute);

            result.ShouldHaveValidationErrorFor(x => x.BatchExpiryInDays)
                .WithErrorMessage(ValidationMessageInvalidOrNullAttribute);
        }

        [Test]
        [TestCase("no")]
        [TestCase("No")]
        public void WhenIsEnabledNo_ThenNoBESCreatedMessage(string isEnabled)
        {
            var bessConfig = new BessConfig
            {
                Name = null,
                ExchangeSetLayout = null,
                ExchangeSetStandard = null,
                EncCellNames = new List<string>(),
                Frequency = "",
                Type = "",
                KeyFileType = "",
                AllowedUsers = new List<string>(),
                AllowedUserGroups = new List<string>(),
                Tags = null,
                ReadMeSearchFilter = "",
                BatchExpiryInDays = 0,
                IsEnabled = isEnabled,
                FileName = "BES.json"
            };
            fakeContext.InstanceToValidate.FileName = bessConfig.FileName;

            TestValidationResult<BessConfig> result = configValidator.TestValidate(bessConfig);

            result.ShouldHaveValidationErrorFor(x => x.IsEnabled)
                .WithErrorMessage("BESS config for file - " + fakeContext.InstanceToValidate.FileName + ", will be skipped for exchange set creation since the attribute value is set to “no”.");
        }

        [Test]
        [TestCase("")]
        [TestCase("Name/")]
        [TestCase("Abcde12345Abcde12345Abcde12345Abcde12345Abcde123451")]
        [TestCase(" ")]
        public void WhenConfigContainsInvalidNameAttribute_ThenThrowValidationError(string name)
        {
            BessConfig bessConfig = GetBessConfig();
            bessConfig.Name = name;

            TestValidationResult<BessConfig> result = configValidator.TestValidate(bessConfig);

            switch (name)
            {
                case "":
                case " ":
                    result.ShouldHaveValidationErrorFor(x => x.Name)
                        .WithErrorMessage(ValidationMessageInvalidOrNullAttribute);
                    break;

                case "Name/":
                    result.ShouldHaveValidationErrorFor(x => x.Name)
                        .WithErrorMessage("Should not have characters \\/:*?\"<>|");
                    break;

                case "Abcde12345Abcde12345Abcde12345Abcde12345Abcde123451":
                    result.ShouldHaveValidationErrorFor(x => x.Name)
                        .WithErrorMessage("Name should be of max 50 characters length");
                    break;
            }
        }

        [Test]
        [TestCase("S631")]
        [TestCase("S-63")]
        [TestCase("57")]
        public void WhenConfigContainsInvalidExchangeSetStandard_ThenThrowValidationError(string exchangeSetStandard)
        {
            BessConfig bessConfig = GetBessConfig();
            bessConfig.ExchangeSetStandard = exchangeSetStandard;

            TestValidationResult<BessConfig> result = configValidator.TestValidate(bessConfig);

            result.ShouldHaveValidationErrorFor(x => x.ExchangeSetStandard)
                .WithErrorMessage("Attribute value is invalid. Expected value is either s63, s57 or s100");
        }

        [Test]
        [TestCase(null)]
        [TestCase("")]
        public void WhenConfigContainsInvalidEncCellNames_ThenThrowValidationError(string? value)
        {
            BessConfig bessConfig = GetBessConfig();
            bessConfig.EncCellNames = new List<string> { value };

            TestValidationResult<BessConfig> result = configValidator.TestValidate(bessConfig);

            result.ShouldHaveValidationErrorFor(x => x.EncCellNames)
                .WithErrorMessage(ValidationMessageInvalidOrNullAttribute);
        }

        [Test]
        [TestCase("")]
        [TestCase("5 4 * *")]
        [TestCase("F 4 * * *")]
        public void WhenConfigContainsInvalidFrequency_ThenThrowValidationError(string frequency)
        {
            BessConfig bessConfig = GetBessConfig();
            bessConfig.Frequency = frequency;

            TestValidationResult<BessConfig> result = configValidator.TestValidate(bessConfig);

            result.ShouldHaveValidationErrorFor(x => x.Frequency)
                .WithErrorMessage("Attribute value is invalid");
        }

        [Test]
        [TestCase("Bespoke")]
        public void WhenConfigContainsInvalidType_ThenThrowValidationError(string type)
        {
            BessConfig bessConfig = GetBessConfig();
            bessConfig.Type = type;

            TestValidationResult<BessConfig> result = configValidator.TestValidate(bessConfig);

            result.ShouldHaveValidationErrorFor(x => x.Type)
                .WithErrorMessage("Attribute value is invalid. Expected value is either BASE, CHANGE or UPDATE");
        }

        [Test]
        [TestCase("KEY_JSON")]
        [TestCase("KEY_XML")]
        public void WhenConfigContainsInvalidKeyFileType_ThenThrowValidationError(string keyFileType)
        {
            BessConfig bessConfig = GetBessConfig();
            bessConfig.KeyFileType = keyFileType;

            TestValidationResult<BessConfig> result = configValidator.TestValidate(bessConfig);

            result.ShouldHaveValidationErrorFor(x => x.KeyFileType)
                .WithErrorMessage("Attribute value is invalid. Expected value is KEY_TEXT, PERMIT_XML or NONE");
        }

        [Test]
        [TestCase(null)]
        [TestCase("")]
        public void WhenConfigContainsInvalidAllowedUsersAndAllowedUsersGroups_ThenThrowValidationError(string? value)
        {
            BessConfig bessConfig = GetBessConfig();
            bessConfig.AllowedUsers = new List<string> { value };
            bessConfig.AllowedUserGroups = new List<string> { value };

            TestValidationResult<BessConfig> result = configValidator.TestValidate(bessConfig);

            result.ShouldHaveValidationErrorFor(x => x.AllowedUsers)
                .WithErrorMessage(ValidationMessageInvalidAcl);
            result.ShouldHaveValidationErrorFor(x => x.AllowedUserGroups)
                .WithErrorMessage(ValidationMessageInvalidAcl);
        }

        [Test]
        [TestCase("Key1", "")]
        [TestCase("", "value1")]
        public void WhenConfigContainsInvalidTags_ThenThrowValidationError(string key, string value)
        {
            BessConfig bessConfig = GetBessConfig();

            bessConfig.Tags = new List<Tag> { new() { Key = key, Value = value } };

            TestValidationResult<BessConfig> result = configValidator.TestValidate(bessConfig);

            result.ShouldHaveValidationErrorFor(x => x.Tags)
                .WithErrorMessage("Key or Value not provided");
        }

        [Test]
        [TestCase(-1)]
        public void WhenConfigContainsInvalidBatchExpiryInDays_ThenThrowValidationError(int batchExpiryInDays)
        {
            BessConfig bessConfig = GetBessConfig();
            bessConfig.BatchExpiryInDays = batchExpiryInDays;

            TestValidationResult<BessConfig> result = configValidator.TestValidate(bessConfig);

            result.ShouldHaveValidationErrorFor(x => x.BatchExpiryInDays)
                .WithErrorMessage("Expected value is natural number, i.e. number greater than 0");
        }
    }
}
