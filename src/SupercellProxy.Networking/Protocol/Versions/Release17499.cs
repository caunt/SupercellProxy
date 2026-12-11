using SupercellProxy.Networking.Protocol.Events.Decoration.Album;
using SupercellProxy.Networking.Protocol.Accounts.DeviceLinking;
using SupercellProxy.Networking.Protocol.Advertisements;
using SupercellProxy.Networking.Protocol.Animals;
using SupercellProxy.Networking.Protocol.Avatars.Names;
using SupercellProxy.Networking.Protocol.Balloons;
using SupercellProxy.Networking.Protocol.Boats;
using SupercellProxy.Networking.Protocol.Boats.States;
using SupercellProxy.Networking.Protocol.Boosters.FreshBeats;
using SupercellProxy.Networking.Protocol.Characters;
using SupercellProxy.Networking.Protocol.ConnectionControl;
using SupercellProxy.Networking.Protocol.Consumables;
using SupercellProxy.Networking.Protocol.Creatures;
using SupercellProxy.Networking.Protocol.CropFields;
using SupercellProxy.Networking.Protocol.Currency;
using SupercellProxy.Networking.Protocol.DailyTasks;
using SupercellProxy.Networking.Protocol.DecorationEvents;
using SupercellProxy.Networking.Protocol.Decorations;
using SupercellProxy.Networking.Protocol.Emotes;
using SupercellProxy.Networking.Protocol.Events.Board;
using SupercellProxy.Networking.Protocol.Events.Boards;
using SupercellProxy.Networking.Protocol.Events.Calendar;
using SupercellProxy.Networking.Protocol.Events.ChainOffers;
using SupercellProxy.Networking.Protocol.Events.ChainOffers.Steps;
using SupercellProxy.Networking.Protocol.Events.ChainOffers.Chapters;
using SupercellProxy.Networking.Protocol.Events.Chronos;
using SupercellProxy.Networking.Protocol.Events.CountyFair;
using SupercellProxy.Networking.Protocol.Events.Decoration;
using SupercellProxy.Networking.Protocol.Events.Decoration.Shop;
using SupercellProxy.Networking.Protocol.Events.Decoration.Reports;
using SupercellProxy.Networking.Protocol.Events.Decoration.Designs;
using SupercellProxy.Networking.Protocol.Events.Decoration.Gallery;
using SupercellProxy.Networking.Protocol.Events.Decoration.StickerBook;
using SupercellProxy.Networking.Protocol.Events.Decoration.Voting;
using SupercellProxy.Networking.Protocol.Events.Derby.Commands;
using SupercellProxy.Networking.Protocol.Events.Derby.Commands.Rewards;
using SupercellProxy.Networking.Protocol.Events.Tasks;
using SupercellProxy.Networking.Protocol.Events.Wrapped;
using SupercellProxy.Networking.Protocol.FarmLayouts;
using SupercellProxy.Networking.Protocol.FarmLayouts.Editing;
using SupercellProxy.Networking.Protocol.FarmLayouts.Names;
using SupercellProxy.Networking.Protocol.FarmPass.Rewards;
using SupercellProxy.Networking.Protocol.FarmPass.Seen;
using SupercellProxy.Networking.Protocol.FarmPass.Tasks;
using SupercellProxy.Networking.Protocol.Fishing.Angus;
using SupercellProxy.Networking.Protocol.Fishing.Molluscs;
using SupercellProxy.Networking.Protocol.Forestry;
using SupercellProxy.Networking.Protocol.GameObjects;
using SupercellProxy.Networking.Protocol.Gifts;
using SupercellProxy.Networking.Protocol.Helpers;
using SupercellProxy.Networking.Protocol.Helpers.Boy;
using SupercellProxy.Networking.Protocol.Homes.Details;
using SupercellProxy.Networking.Protocol.Inventory.Shop;
using SupercellProxy.Networking.Protocol.Mail;
using SupercellProxy.Networking.Protocol.MapGame.Animals;
using SupercellProxy.Networking.Protocol.MapGame.Membership;
using SupercellProxy.Networking.Protocol.MapGame.Seen;
using SupercellProxy.Networking.Protocol.MapGame.Wallets;
using SupercellProxy.Networking.Protocol.MapGame.Tasks;
using SupercellProxy.Networking.Protocol.MiniPass;
using SupercellProxy.Networking.Protocol.MovieTickets;
using SupercellProxy.Networking.Protocol.Neighborhoods.Membership;
using SupercellProxy.Networking.Protocol.Neighborhoods;
using SupercellProxy.Networking.Protocol.Neighborhoods.Chat;
using SupercellProxy.Networking.Protocol.Neighborhoods.Chat.Reactions;
using SupercellProxy.Networking.Protocol.Neighborhoods.Objects;
using SupercellProxy.Networking.Protocol.Neighborhoods.Requests;
using SupercellProxy.Networking.Protocol.Neighborhoods.Rewards;
using SupercellProxy.Networking.Protocol.Neighborhoods.Tasks;
using SupercellProxy.Networking.Protocol.Newspapers;
using SupercellProxy.Networking.Protocol.Offers;
using SupercellProxy.Networking.Protocol.Orders;
using SupercellProxy.Networking.Protocol.PrizeWheels;
using SupercellProxy.Networking.Protocol.Production;
using SupercellProxy.Networking.Protocol.Production.TimeCuts;
using SupercellProxy.Networking.Protocol.Production.Mastery;
using SupercellProxy.Networking.Protocol.Progression;
using SupercellProxy.Networking.Protocol.Rankings;
using SupercellProxy.Networking.Protocol.Reengagement;
using SupercellProxy.Networking.Protocol.Rewards;
using SupercellProxy.Networking.Protocol.RoadsideShops;
using SupercellProxy.Networking.Protocol.RoadsideShops.AiShop;
using SupercellProxy.Networking.Protocol.RoadsideShops.Stands;
using SupercellProxy.Networking.Protocol.Sanctuary;
using SupercellProxy.Networking.Protocol.Screens;
using SupercellProxy.Networking.Protocol.Settings;
using SupercellProxy.Networking.Protocol.Settings.Ads;
using SupercellProxy.Networking.Protocol.Settings.Preferences;
using SupercellProxy.Networking.Protocol.Surveys;
using SupercellProxy.Networking.Protocol.Telemetry;
using SupercellProxy.Networking.Protocol.Town.Circus;
using SupercellProxy.Networking.Protocol.Town.Trains;
using SupercellProxy.Networking.Protocol.Turns;
using SupercellProxy.Networking.Protocol.Visitors;
using SupercellProxy.Networking.Protocol.Visitors.Friendship;
using SupercellProxy.Networking.Protocol.Visitors.Orders;
using SupercellProxy.Networking.Protocol.Visitors.Quests;
using SupercellProxy.Networking.Protocol.Workbench;


using SupercellProxy.Networking.Protocol.Achievements;
using SupercellProxy.Networking.Protocol.FarmTogether;
using SupercellProxy.Networking.Protocol.Fishing.Fishes;
using SupercellProxy.Networking.Protocol.Fishing.Progression;
using SupercellProxy.Networking.Protocol.GameObjects.Placement;

using SupercellProxy.Networking.Protocol.Accounts.SupercellId;
using SupercellProxy.Networking.Protocol.Boats.Help;
using SupercellProxy.Networking.Protocol.Derby;
using SupercellProxy.Networking.Protocol.FarmTogether.Invites;
using SupercellProxy.Networking.Protocol.FarmTogether.Team;
using SupercellProxy.Networking.Protocol.Neighborhoods.Help;

using static SupercellProxy.Networking.Protocol.Versions.GameRelease;

namespace SupercellProxy.Networking.Protocol.Versions;

/// <summary>
/// Hay Day 1.74.99: renumbered commands and messages, and the ones it dropped. Generated on 2026-12-08 by aligning every native command
/// and message class of the 1.73.81 and 1.74.99 iOS binaries in source (vtable) order by their code; see the release update notes.
/// </summary>
internal static class Release17499
{
    /// <summary>Gets the release version.</summary>
    public static Version Version { get; } = new(major: 1, minor: 74, build: 99);

    /// <summary>Gets the release and its id table.</summary>
    internal static GameRelease Release => field ??= new GameRelease(Version,
        Commands:
        [
            Command(AcknowledgeBoatCommand.Codec, id: 849),
            Command(AcknowledgeChainOfferChapterIntroCommand.Codec, id: 823),
            Command(AcknowledgeEventSequenceCommand.Codec, id: 1080),
            Command(AcknowledgePerformanceProfilingCommand.Codec, id: 884),
            Command(ActivateMovieTicketCommand.Codec, id: 1025),
            Command(AddShopBadgesCommand.Codec, id: 801),
            Command(AdvanceBoatStateCommand.Codec, id: 857),
            Command(AdvanceReengagementFlowCommand.Codec, id: 798),
            Command(AdvertiseRoadsideListingCommand.Codec, id: 536),
            Command(ApplyConsumableToFieldCommand.Codec, id: 1150),
            Command(FillCountyFairCrateCommand.Codec, id: 1137),
            Command(AcknowledgeWorkbenchPerkCommand.Codec, id: 821),
            Command(BuyBuildingMasteryCommand.Codec, id: 1153),
            Command(BuyCropSeedsCommand.Codec, id: 572),
            Command(ReviveCountyFairStreakCommand.Codec, id: 847),
            Command(BuyExtraNeighborhoodObjectTaskCommand.Codec, id: 780),
            Command(BuyFreshBeatCommand.Codec, id: 506),
            Command(BuyMapGameFuelSpinCommand.Codec, id: 781),
            Command(BuyVisitorItemCommand.Codec, id: 756),
            Command(BuyWheelSpinWithDiamondsCommand.Codec, id: 550),
            Command(CallLumberjackCommand.Codec, id: 648),
            Command(CancelRoadsideListingCommand.Codec, id: 882),
            Command(CatchCreatureCommand.Codec, id: 1062),
            Command(ClaimBoyBoxCommand.Codec, id: 599),
            Command(ClaimChainOfferStepCommand.Codec, id: 573),
            Command(OpenDailyTaskBoxCommand.Codec, id: 881),
            Command(ClaimDecisionBoxCommand.Codec, id: 865),
            Command(ClaimDecoStickerBookCollectionRewardCommand.Codec, id: 759),
            Command(ClaimDecoStickerBookPageRewardCommand.Codec, id: 1194),
            Command(ClaimDecoStickerBookRewardCommand.Codec, id: 744),
            Command(ClaimDecorationEventChallengesCommand.Codec, id: 537),
            Command(ClaimDerbyPlacementRewardsCommand.Codec, id: 622),
            Command(ClaimEventBoardSeenRewardCommand.Codec, id: 752),
            Command(ClaimFarmPassLoopRewardCommand.Codec, id: 1192),
            Command(ClaimFreeDiamondsCommand.Codec, id: 659),
            Command(CollectMapGameDailyQuestChickenCommand.Codec, id: 873),
            Command(BreakMapGamePiggyBankCommand.Codec, id: 838),
            Command(ClaimMapGameFuelPrizeCommand.Codec, id: 844),
            Command(ClaimMiniPassRewardCommand.Codec, id: 917),
            Command(ClaimNeighborhoodObjectRewardCommand.Codec, id: 583),
            Command(ClaimNeighborhoodObjectVisualRewardCommand.Codec, id: 943),
            Command(SetSurveyStateCommand.Codec, id: 602),
            Command(GiveVisitorFriendshipGiftCommand.Codec, id: 883),
            Command(ClearActiveDerbyTaskCommand.Codec, id: 1190),
            Command(ClearMovieTicketShopNotificationsCommand.Codec, id: 692),
            Command(ClearNeighborhoodDonationNotificationCommand.Codec, id: 817),
            Command(CloseWheelCarCommand.Codec, id: 876),
            Command(CollectAllLettersCommand.Codec, id: 635),
            Command(CollectAngusPearlsCommand.Codec, id: 660),
            Command(CollectAnimalProductCommand.Codec, id: 1082),
            Command(CollectBuildingProductCommand.Codec, id: 535),
            Command(CollectCalendarGiftCommand.Codec, id: 969),
            Command(CollectDailyTaskBoxCommand.Codec, id: 1163),
            Command(CollectFruitCommand.Codec, id: 1008),
            Command(CollectHelperAreaCommand.Codec, id: 1120),
            Command(CollectMovieTicketRewardCommand.Codec, id: 603),
            Command(CollectNeighborhoodDonationCommand.Codec, id: 789),
            Command(CollectPostmanDeliveryCommand.Codec, id: 909),
            Command(CollectRoadsideSaleProceedsCommand.Codec, id: 1000),
            Command(CollectSanctuaryVisitorGiftCommand.Codec, id: 1148),
            Command(CollectTruckDeliveryRewardsCommand.Codec, id: 1196),
            Command(CompleteVisitorQuestCommand.Codec, id: 800),
            Command(CompleteBoatOrderCommand.Codec, id: 964),
            Command(CompleteBoyInteractionCommand.Codec, id: 1092),
            Command(CompleteDecorationEventChallengeChainCommand.Codec, id: 513),
            Command(CompleteNeighborhoodObjectTaskCommand.Codec, id: 714),
            Command(ConstructGameObjectCommand.Codec, id: 1181),
            Command(CreateRoadsideListingCommand.Codec, id: 766),
            Command(DecorationEventDesignServerCommand.Codec, id: 1226),
            Command(DecorationEventTutorialCommand.Codec, id: 1138),
            Command(DecorationVoteCandidatesServerCommand.Codec, id: 1237),
            Command(DiscardBoatOrderCommand.Codec, id: 520),
            Command(DiscardCountyFairCrateCommand.Codec, id: 763),
            Command(RejectVisitorQuestCommand.Codec, id: 945),
            Command(AcceptVisitorQuestCommand.Codec, id: 1141),
            Command(DispatchCircusTrainCommand.Codec, id: 783),
            Command(MarkDecorationEventResubmitSeenCommand.Codec, id: 640),
            Command(EnterBoyIntervalRestCommand.Codec, id: 861),
            Command(EnterEditModeCommand.Codec, id: 1195),
            Command(FeedAngusCommand.Codec, id: 1169),
            Command(FeedLivestockAnimalCommand.Codec, id: 965),
            Command(FillBoatCrateCommand.Codec, id: 1125),
            Command(FinishBuildingMasteryWithDiamondsCommand.Codec, id: 1118),
            Command(FulfillFarmVisitorOrderCommand.Codec, id: 915),
            Command(ClaimVisitorFriendshipRewardCommand.Codec, id: 921),
            Command(HarvestFieldCommand.Codec, id: 1116),
            Command(HarvestFieldGainCommand.Codec, id: 1160),
            Command(InstantCompleteProductionCommand.Codec, id: 906),
            Command(LoadFarmLayoutsServerCommand.Codec, id: 1326),
            Command(MarkPeopleQuestTutorialSeenCommand.Codec, id: 1193),
            Command(MarkBoatSeenCommand.Codec, id: 952),
            Command(MarkBoatTrackCycleIntroSeenCommand.Codec, id: 931),
            Command(MarkBuildingMasteryExplainerSeenCommand.Codec, id: 925),
            Command(MarkChainOfferSeenCommand.Codec, id: 699),
            Command(MarkChronosEventUserInterfaceOpenedCommand.Codec, id: 988),
            Command(MarkCountyFairOpenedCommand.Codec, id: 1076),
            Command(MarkDailyTasksSeenCommand.Codec, id: 1108),
            Command(MarkDecoStickerBookOpenedCommand.Codec, id: 975),
            Command(SetDecorationEventShownLikesCommand.Codec, id: 815),
            Command(RefillDecorationVotesCommand.Codec, id: 1183),
            Command(MarkEditModeIntroSeenCommand.Codec, id: 613),
            Command(MarkEmotesSeenCommand.Codec, id: 679),
            Command(MarkEventBoardOfferSeenCommand.Codec, id: 957),
            Command(MarkEventTasksSeenCommand.Codec, id: 704),
            Command(MarkFacebookAdClickedCommand.Codec, id: 858),
            Command(MarkFarmPassIntroSeenCommand.Codec, id: 970),
            Command(MarkFarmPassPointsSeenCommand.Codec, id: 908),
            Command(MarkFarmPassTasksSeenCommand.Codec, id: 676),
            Command(MarkFreshBeatsSeenCommand.Codec, id: 732),
            Command(MarkInstagramAdClickedCommand.Codec, id: 746),
            Command(MarkMapGameCompletedQuestsSeenCommand.Codec, id: 1097),
            Command(MarkMapGameCurrentQuestsSeenCommand.Codec, id: 1105),
            Command(MarkMapGameSunPointsSeenCommand.Codec, id: 1100),
            Command(MarkNeighborhoodTasksSeenCommand.Codec, id: 979),
            Command(MarkTermsOfServiceSeenCommand.Codec, id: 991),
            Command(MarkTimeLimitedOfferSeenCommand.Codec, id: 1134),
            Command(MarkTrackingConfirmationSeenCommand.Codec, id: 770),
            Command(MarkVouchersHintSeenCommand.Codec, id: 880),
            Command(MarkWeiboAdClickedCommand.Codec, id: 1056),
            Command(OffloadMapGameAnimalsCommand.Codec, id: 650),
            Command(OpenCalendarGiftBoxCommand.Codec, id: 1011),
            Command(ShowDailyStreakRefillCostCommand.Codec, id: 802),
            Command(ShowFarmPassReminderCommand.Codec, id: 791),
            Command(OpenMiniPassChestCommand.Codec, id: 978),
            Command(OpenMolluscCommand.Codec, id: 647),
            Command(PinDecorationEventPhotoCommand.Codec, id: 953),
            Command(PlaceEditModeObjectsCommand.Codec, id: 633),
            Command(AcknowledgeProductionTimeCutCommand.Codec, id: 825),
            Command(PlantFieldCommand.Codec, id: 892),
            Command(PlayMiniPassFinaleCommand.Codec, id: 977),
            Command(PostmanStateCommand.Codec, id: 585),
            Command(HideDecorationEventPhotoCommand.Codec, id: 523),
            Command(PurchaseLivestockAnimalCommand.Codec, id: 1175),
            Command(PurchaseRoadsideAdvertisementCreditCommand.Codec, id: 1122),
            Command(ReceiveCircusTrainCommand.Codec, id: 1156),
            Command(RecordStorageSignpostRankCommand.Codec, id: 1072),
            Command(BuyDailyTaskPatchesCommand.Codec, id: 741),
            Command(RefreshBoatOrdersCommand.Codec, id: 614),
            Command(ClaimReactivateDerbyTaskPerkCommand.Codec, id: 830),
            Command(RestoreStoredLayoutObjectsCommand.Codec, id: 946),
            Command(RefreshTruckOrderCommand.Codec, id: 919),
            Command(RejectBoyOfferCommand.Codec, id: 831),
            Command(RemoveShopBadgesCommand.Codec, id: 1024),
            Command(ReportHayDayWrappedCommand.Codec, id: 918),
            Command(ClaimPendingLevelRewardsCommand.Codec, id: 1021),
            Command(RequestJoinMapGameCommand.Codec, id: 913),
            Command(RequestLeaveMapGameCommand.Codec, id: 1187),
            Command(RequestNewspaperCommand.Codec, id: 1001),
            Command(RequestPersonalTrainDepartureCommand.Codec, id: 720),
            Command(RequestRoadsidePurchaseCommand.Codec, id: 940),
            Command(RerollAiRoadsideShopCommand.Codec, id: 644),
            Command(MarkDailyStreakTasksSeenCommand.Codec, id: 630),
            Command(MarkScidReminderShownCommand.Codec, id: 894),
            Command(ResetDerbyRewardsCommand.Codec, id: 663),
            Command(ResetWheelCarCommand.Codec, id: 723),
            Command(RespondToBoatTimeExtensionCommand.Codec, id: 579),
            Command(MarkYarnPointsSeenCommand.Codec, id: 1048),
            Command(MarkCountyFairStreakSeenCommand.Codec, id: 654),
            Command(ReportDecorationEventDesignCommand.Codec, id: 683),
            Command(SelectBoatOrderCommand.Codec, id: 848),
            Command(ResolveDailyStreakCommand.Codec, id: 954),
            Command(AcknowledgeCompletedWorkbenchJobsCommand.Codec, id: 795),
            Command(SetAngusInteractionCommand.Codec, id: 1130),
            Command(SetChatMutedServerCommand.Codec, id: 1383),
            Command(SetChainOfferLastSeenStepProgressCommand.Codec, id: 776),
            Command(SetEventNotificationEnabledCommand.Codec, id: 1037),
            Command(SetMiniPassStateFlagsCommand.Codec, id: 775),
            Command(SetNeighborhoodObjectLeaderboardScoresCommand.Codec, id: 806),
            Command(SetPlayerNameCommand.Codec, id: 787),
            Command(SetSupercellStorePromotionAllowedCommand.Codec, id: 1114),
            Command(SettleBoatTrackPointsCommand.Codec, id: 869),
            Command(BuyDecorationEventShopItemCommand.Codec, id: 1132),
            Command(SpawnBalloonCommand.Codec, id: 870),
            Command(SpeedUpBoatCommand.Codec, id: 582),
            Command(SpeedUpCountyFairRegenerationCommand.Codec, id: 563),
            Command(SpeedUpMapGameTaskCommand.Codec, id: 905),
            Command(SpeedUpTrainCommand.Codec, id: 598),
            Command(UnlockMiniPassPremiumCommand.Codec, id: 557),
            Command(FinishWorkbenchPerkBuildWithDiamondsCommand.Codec, id: 1095),
            Command(StartBuildingProductionCommand.Codec, id: 1009),
            Command(StartFarmPassSeasonCommand.Codec, id: 544),
            Command(StartHarvestFieldCommand.Codec, id: 1146),
            Command(StartTruckDeliveryCommand.Codec, id: 524),
            Command(DeliverVisitorQuestGoodsCommand.Codec, id: 1186),
            Command(StartWheelSpinCommand.Codec, id: 1131),
            Command(StartWorkbenchPerkBuildCommand.Codec, id: 792),
            Command(SubmitDecorationEventDesignCommand.Codec, id: 664),
            Command(SubmitDecorationVoteCommand.Codec, id: 624),
            Command(SwapNeighborhoodObjectTaskCommand.Codec, id: 1123),
            Command(DismissInactiveNeighborhoodNoticeCommand.Codec, id: 562),
            Command(ToggleEventTypeLikeCommand.Codec, id: 511),
            Command(CancelQueuedProductionCommand.Codec, id: 939),
            Command(UnlockRoadsideStandCommand.Codec, id: 897),
            Command(UseConsumableCommand.Codec, id: 1115),
            Command(UseCountyFairLuckyTicketCommand.Codec, id: 593),
            Command(VisitedBoatStateServerCommand.Codec, id: 1334),
            Command(WakeBoyFromRestCommand.Codec, id: 872),
            RemovedCommand(SpinMapGameFuelWheelCommand.Codec),
            Command(VisitedTreeRevivalServerCommand.Codec, id: 1356),
            Command(FarmTogetherPointsServerCommand.Codec, id: 1348),
            Command(MarkFishNewTagSeenCommand.Codec, id: 510),
            Command(ClaimFishAchievementRewardCommand.Codec, id: 703),
            Command(ClaimFishingXpConversionCommand.Codec, id: 705),
            Command(MarkVisitorSeenCommand.Codec, id: 890),
            Command(MarkAchievementsSeenCommand.Codec, id: 1065),
            Command(PaintGameObjectsCommand.Codec, id: 702),
            Command(BuyConsumableBundleCommand.Codec, id: 503),
            Command(CollectOnFarmRewardBoxCommand.Codec, id: 701),
            Command(ReorderProductionQueueCommand.Codec, id: 657),
            Command(MarkGeneratedConsumablesSeenCommand.Codec, id: 862),
            Command(MarkConsumableBundleSeenCommand.Codec, id: 577),
            Command(MarkConsumablesInformationPopupSeenCommand.Codec, id: 836),
            Command(ClaimFarmTogetherMilestoneRewardCommand.Codec, id: 560),
            Command(DonateFarmTogetherProductCommand.Codec, id: 807),
            Command(MarkFarmTogetherEmoteShownCommand.Codec, id: 1088),
            Command(FinishConsumableTimerCommand.Codec, id: 715),
            Command(ClearConsumableAdTicketNotificationCommand.Codec, id: 1033),
            Command(MarkVisitorFriendshipLevelSeenCommand.Codec, id: 753),
        ],
        Messages:
        [
            Message<BuyFromNewspaperAdvertisementMessage>(id: 15024),
            Message<ClaimAdvertisementRewardMessage>(id: 14730),
            Message<RequestFeaturingDesignsMessage>(id: 19309),
            Message<DecorationDesignMessage>(id: 26649),
            Message<RequestFarmTogetherReceivedInvitesMessage>(id: 10246),
            Message<RequestFarmTogetherSentInvitesMessage>(id: 10780),
            Message<RequestFarmTogetherInvitablePlayersMessage>(id: 15022),
            Message<FarmTogetherInvitablePlayersMessage>(id: 24360),
            Message<SendFarmTogetherInviteMessage>(id: 16835),
            Message<AcceptFarmTogetherInviteMessage>(id: 13434),
            Message<DeclineFarmTogetherInviteMessage>(id: 19954),
            Message<CancelFarmTogetherInviteMessage>(id: 11240),
            Message<FarmTogetherInviteCountMessage>(id: 22182),
            Message<FarmTogetherInvitesMessage>(id: 22476),
            Message<RequestFarmTogetherStateMessage>(id: 16591),
            Message<LeaveFarmTogetherTeamMessage>(id: 13675),
            Message<SendFarmTogetherEmoteMessage>(id: 11144),
            Message<FarmTogetherRequestResultMessage>(id: 29034),
            Message<FarmTogetherStateMessage>(id: 20922),
            RemovedMessage<DeviceLinkNoticeMessage>(),
            RemovedMessage<RequestNeighborhoodDerbyComparisonMessage>(),
            RemovedMessage<NeighborhoodHelpEntriesMessage>(),
            RemovedMessage<RoadsideShopSlotUpdatedMessage>(),
            RemovedMessage<NotifyOnBoatHelpRequestedMessage>(),
            RemovedMessage<NotifyVisitorsOnBoatHelpReceivedMessage>(),
            RemovedMessage<SupercellIdAccountAlreadyBoundMessage>(),
            Message<EndClientTurnMessage>(id: 15043),
            Message<FeaturingDesignListMessage>(id: 28211),
            Message<GameModeNoticeMessage>(id: 20800),
            Message<HomeIntegerListsMessage>(id: 26261),
            Message<MarkStickerBookSeenMessage>(id: 11445),
            Message<OpenHamburgerMenuMessage>(id: 12310),
            Message<PerformanceProfilingSettingsMessage>(id: 29155),
            Message<ReactToStreamEntryMessage>(id: 12331),
            Message<RemoveStreamEntryReactionMessage>(id: 11620),
            Message<ReportAdvertisementRevenueMessage>(id: 12220),
            Message<ReportAdvertisementStartedMessage>(id: 16751),
            Message<ReportAdvertisementWatchedMessage>(id: 13692),
            Message<ReportEventSeenMessage>(id: 11565),
            Message<ReportGameModeEnteredMessage>(id: 15462),
            Message<RequestDecorationEventPhaseMessage>(id: 16801),
            Message<RequestEventLeaderboardMessage>(id: 14747),
            Message<RequestHomeIntegerListsMessage>(id: 15772),
            Message<SaveEditModeLayoutMessage>(id: 18871),
            Message<SendNeighborhoodEmoteMessage>(id: 11814),
            Message<SetNotificationSettingsMessage>(id: 16166),
            Message<StreamEntryReactionCountMessage>(id: 21363),
            Message<StreamEntryReactionMessage>(id: 22706),
            Message<StreamEntryReactionRemovedMessage>(id: 23073),
            Message<UploadDecorationDesignMessage>(id: 19241),
            Message<VoteForDecorationDesignMessage>(id: 14925),
            Message<RequestDecorationDesignMessage>(id: 13517),
            Message<DismissVisitorOrderMessage>(id: 14933),
            Message<ClientScreenEventMessage>(id: 12410),
            Message<ReportSupercellIdAgeUnavailableMessage>(id: 14904),
            Message<StreamEntryReactionAddedMessage>(id: 29537),
        ]);
}
