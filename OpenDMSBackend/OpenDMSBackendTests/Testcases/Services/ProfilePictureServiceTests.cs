using GRYLibrary.Core.APIServer.Services.Init;
using GRYLibrary.Core.APIServer.Services.Interfaces;
using GRYLibrary.Core.APIServer.Services.Logger;
using GRYLibrary.Core.APIServer.Services.OtherServices;
using GRYLibrary.Core.Exceptions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using OpenDMSBackend.Core.Configuration;
using OpenDMSBackend.Core.Model.BusinessTypes;
using OpenDMSBackend.Core.Services;
using OpenDMSBackend.Tests.TestUtilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;

namespace OpenDMSBackend.Tests.Testcases.Services
{
    [TestClass]
    public class ProfilePictureServiceTests
    {
        private const string EMailAddress = "user@example.com";
        private static readonly byte[] _Picture1 = new byte[] { 1, 2, 3 };
        private static readonly byte[] _Picture2 = new byte[] { 4, 5, 6, 7 };
        private IPersistence _Persistence = default!;
        private IBusinessLogicService _BusinessLogicService = default!;
        private Mock<IGravatarClient> _GravatarClient = default!;
        private DateTimeOffset _Now;
        private ProfilePictureService _ProfilePictureService = default!;
        private string _AdministratorUserId = default!;
        private string _UserId = default!;

        [TestInitialize]
        public void Initialize()
        {
            ITimeService timeService = new TimeService();
            (TransientPersistence, ISet<IDisposable>) persistenceD = OpenDMSBackend.Tests.TestUtilities.Utilities.GetTransientPersistence(timeService);
            this._Persistence = persistenceD.Item1;
            ServicesForTests.CreateServices(this._Persistence, timeService, true, out this._BusinessLogicService, out IInitializationService<CommandlineParameter> initializationService);
            initializationService.Initialize(new CommandlineParameter());
            this._AdministratorUserId = this._Persistence.GetAllUsers().Keys.Single(userId => this._BusinessLogicService.UserIsAdministrator(userId));
            this._UserId = this._BusinessLogicService.RegisterExternalUser($"user-{Guid.NewGuid()}", "exampleprovider", Guid.NewGuid().ToString(), EMailAddress).Id;
            this._GravatarClient = new Mock<IGravatarClient>(MockBehavior.Strict);
            this._Now = new DateTimeOffset(2026, 12, 7, 12, 0, 0, TimeSpan.Zero);
            Mock<ITimeService> timeServiceOfProfilePictures = new Mock<ITimeService>(MockBehavior.Strict);
            timeServiceOfProfilePictures.Setup(service => service.GetCurrentLocalTimeAsDateTimeOffset()).Returns(() => this._Now);
            Mock<IServerLog> serverLog = new Mock<IServerLog>() { DefaultValue = DefaultValue.Mock };
            Mock<IAuditLog> auditLog = new Mock<IAuditLog>() { DefaultValue = DefaultValue.Mock };
            this._ProfilePictureService = new ProfilePictureService(this._Persistence, this._BusinessLogicService, this._GravatarClient.Object, timeServiceOfProfilePictures.Object, serverLog.Object, auditLog.Object);
        }

        [TestMethod(DisplayName = nameof(NoPictureIsDeliveredAndGravatarIsNotAskedAsLongAsItIsNotEnabledTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public void NoPictureIsDeliveredAndGravatarIsNotAskedAsLongAsItIsNotEnabledTest()
        {
            // arrange: the strict mock lets every request to Gravatar fail the test.

            // act
            ProfilePicture? picture = this._ProfilePictureService.GetProfilePictureOfUser(this._UserId);

            // assert
            Assert.IsFalse(this._ProfilePictureService.GetProfilePicturesFromGravatarAreEnabled());
            Assert.IsNull(picture);
            Assert.IsNull(this._Persistence.GetProfilePictureOfUser(this._UserId));
        }

        [TestMethod(DisplayName = nameof(OnlyAnAdministratorCanEnableTheRetrievalFromGravatarTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public void OnlyAnAdministratorCanEnableTheRetrievalFromGravatarTest()
        {
            // act & assert: a regular user is refused and the setting stays unchanged.
            Assert.ThrowsExactly<NotAuthorizedException>(() => this._ProfilePictureService.SetProfilePicturesFromGravatarAreEnabled(this._UserId, true));
            Assert.IsFalse(this._ProfilePictureService.GetProfilePicturesFromGravatarAreEnabled());

            // act & assert: an administrator can enable and disable it.
            this._ProfilePictureService.SetProfilePicturesFromGravatarAreEnabled(this._AdministratorUserId, true);
            Assert.IsTrue(this._ProfilePictureService.GetProfilePicturesFromGravatarAreEnabled());
            this._ProfilePictureService.SetProfilePicturesFromGravatarAreEnabled(this._AdministratorUserId, false);
            Assert.IsFalse(this._ProfilePictureService.GetProfilePicturesFromGravatarAreEnabled());
        }

        [TestMethod(DisplayName = nameof(PictureIsRetrievedOnceStoredAndDeliveredFromTheStorageTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public void PictureIsRetrievedOnceStoredAndDeliveredFromTheStorageTest()
        {
            // arrange
            this._ProfilePictureService.SetProfilePicturesFromGravatarAreEnabled(this._AdministratorUserId, true);
            this._GravatarClient.Setup(client => client.GetProfilePicture(EMailAddress)).Returns(new RetrievedPicture(_Picture1, "image/png"));

            // act
            ProfilePicture? firstAnswer = this._ProfilePictureService.GetProfilePictureOfUser(this._UserId);
            this._Now = this._Now + ProfilePictureService.RefreshInterval - TimeSpan.FromSeconds(1);
            ProfilePicture? secondAnswer = this._ProfilePictureService.GetProfilePictureOfUser(this._UserId);

            // assert
            Assert.IsNotNull(firstAnswer);
            Assert.AreEqual(Convert.ToBase64String(_Picture1), firstAnswer.PictureAsBase64);
            Assert.AreEqual("image/png", firstAnswer.MimeType);
            Assert.IsNotNull(secondAnswer);
            Assert.AreEqual(Convert.ToBase64String(_Picture1), secondAnswer.PictureAsBase64);
            Assert.AreEqual(Convert.ToBase64String(_Picture1), this._Persistence.GetProfilePictureOfUser(this._UserId)!.PictureAsBase64);
            this._GravatarClient.Verify(client => client.GetProfilePicture(EMailAddress), Times.Once());
        }

        [TestMethod(DisplayName = nameof(StoredPictureIsUpdatedWhenItIsOutdatedTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public void StoredPictureIsUpdatedWhenItIsOutdatedTest()
        {
            // arrange
            this._ProfilePictureService.SetProfilePicturesFromGravatarAreEnabled(this._AdministratorUserId, true);
            this._GravatarClient.Setup(client => client.GetProfilePicture(EMailAddress)).Returns(new RetrievedPicture(_Picture1, "image/png"));
            this._ProfilePictureService.GetProfilePictureOfUser(this._UserId);
            this._GravatarClient.Setup(client => client.GetProfilePicture(EMailAddress)).Returns(new RetrievedPicture(_Picture2, "image/jpeg"));
            this._Now = this._Now + ProfilePictureService.RefreshInterval;

            // act
            ProfilePicture? answer = this._ProfilePictureService.GetProfilePictureOfUser(this._UserId);

            // assert
            Assert.IsNotNull(answer);
            Assert.AreEqual(Convert.ToBase64String(_Picture2), answer.PictureAsBase64);
            Assert.AreEqual("image/jpeg", answer.MimeType);
            Assert.AreEqual(Convert.ToBase64String(_Picture2), this._Persistence.GetProfilePictureOfUser(this._UserId)!.PictureAsBase64);
            this._GravatarClient.Verify(client => client.GetProfilePicture(EMailAddress), Times.Exactly(2));
        }

        [TestMethod(DisplayName = nameof(MissingPictureIsRememberedSoThatGravatarIsNotAskedOnEveryRequestTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public void MissingPictureIsRememberedSoThatGravatarIsNotAskedOnEveryRequestTest()
        {
            // arrange
            this._ProfilePictureService.SetProfilePicturesFromGravatarAreEnabled(this._AdministratorUserId, true);
            this._GravatarClient.Setup(client => client.GetProfilePicture(EMailAddress)).Returns((RetrievedPicture?)null);

            // act
            ProfilePicture? firstAnswer = this._ProfilePictureService.GetProfilePictureOfUser(this._UserId);
            ProfilePicture? secondAnswer = this._ProfilePictureService.GetProfilePictureOfUser(this._UserId);

            // assert
            Assert.IsNull(firstAnswer);
            Assert.IsNull(secondAnswer);
            this._GravatarClient.Verify(client => client.GetProfilePicture(EMailAddress), Times.Once());
        }

        [TestMethod(DisplayName = nameof(UserWithoutEMailAddressHasNoPictureAndGravatarIsNotAskedTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public void UserWithoutEMailAddressHasNoPictureAndGravatarIsNotAskedTest()
        {
            // arrange: a user who registered with a password has no email-address.
            this._ProfilePictureService.SetProfilePicturesFromGravatarAreEnabled(this._AdministratorUserId, true);
            string userWithoutEMailAddressId = this._BusinessLogicService.Register($"user-{Guid.NewGuid()}", "password");

            // act
            ProfilePicture? answer = this._ProfilePictureService.GetProfilePictureOfUser(userWithoutEMailAddressId);

            // assert: the strict mock would have failed the test if Gravatar had been asked.
            Assert.IsNull(answer);
        }

        [TestMethod(DisplayName = nameof(StoredPictureIsStillDeliveredWhenGravatarCanNotBeReachedTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public void StoredPictureIsStillDeliveredWhenGravatarCanNotBeReachedTest()
        {
            // arrange
            this._ProfilePictureService.SetProfilePicturesFromGravatarAreEnabled(this._AdministratorUserId, true);
            this._GravatarClient.Setup(client => client.GetProfilePicture(EMailAddress)).Returns(new RetrievedPicture(_Picture1, "image/png"));
            this._ProfilePictureService.GetProfilePictureOfUser(this._UserId);
            this._GravatarClient.Setup(client => client.GetProfilePicture(EMailAddress)).Throws(new HttpRequestException("not reachable"));
            this._Now = this._Now + ProfilePictureService.RefreshInterval;

            // act
            ProfilePicture? answer = this._ProfilePictureService.GetProfilePictureOfUser(this._UserId);

            // assert
            Assert.IsNotNull(answer);
            Assert.AreEqual(Convert.ToBase64String(_Picture1), answer.PictureAsBase64);
        }

        [TestMethod(DisplayName = nameof(NoPictureIsDeliveredAnymoreAfterTheRetrievalWasDisabledTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public void NoPictureIsDeliveredAnymoreAfterTheRetrievalWasDisabledTest()
        {
            // arrange
            this._ProfilePictureService.SetProfilePicturesFromGravatarAreEnabled(this._AdministratorUserId, true);
            this._GravatarClient.Setup(client => client.GetProfilePicture(EMailAddress)).Returns(new RetrievedPicture(_Picture1, "image/png"));
            this._ProfilePictureService.GetProfilePictureOfUser(this._UserId);
            this._ProfilePictureService.SetProfilePicturesFromGravatarAreEnabled(this._AdministratorUserId, false);

            // act
            ProfilePicture? answer = this._ProfilePictureService.GetProfilePictureOfUser(this._UserId);

            // assert
            Assert.IsNull(answer);
        }

        [TestMethod(DisplayName = nameof(GravatarHashIsTheSha256HashOfTheTrimmedLowercaseEMailAddressTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void GravatarHashIsTheSha256HashOfTheTrimmedLowercaseEMailAddressTest()
        {
            // arrange
            string emailAddress = "  User@Example.COM ";

            // act
            string hash = GravatarClient.GetHash(emailAddress);

            // assert
            Assert.AreEqual("b4c9a289323b21a01c3e940f150eb9b8c542587f1abfd8f0e1cc1ffc5e475514", hash);
        }
    }
}
