using LearnMe.DefineMe;
using LearnMe.DefineMe.Data;
using LearnMe.DefineMe.Execution_Trace;
using LearnMe.HepMe;
using LearnMe.InformMe;
using Microsoft.Identity.Client.Extensions.Msal;
using Microsoft.IdentityModel.Protocols;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Speech.Synthesis;

namespace LearnMe.DriveMe.Betting
{
    public class BettingOrchestrator
    {
        BabyDriver _babyDriver;
        private bool _waitingForStreamsToComplete;
        int _totalGamesProcessed = 0;
        int _maxStreams = 5;

        List<GameType> _workingGameTypes;
        Dictionary<GameType, List<EventType>> _workingGameTypeEvents;
        Dictionary<EventType, List<EventGame>> _workingEventGames;
        Dictionary<EventGame, List<BettingCategory>> _workingGameBettingCategories;
        Dictionary<BettingCategory, List<BettingOption>> _workingBettingCategoryOptions;
        ElementRule _SelectGameTypeElementRule = ElementRuleIM.ReadRule(3047);
        //activity rule 24 is 'sporting event' which is for the sporting event sections
        ActivityRule _EventTypeActivityRule = ActivityRuleIM.ReadRule(24);
        //activity rule 25 is 'sporting game' which is for the sporting game sections
        ActivityRule _EventGameActivityRule = ActivityRuleIM.ReadRule(25);
        //element rule 3045 is 'game selection' which is for selectiing the games in each event
        ElementRule _SelectGameElementRule = ElementRuleIM.ReadRule(3045);
        //activity rule 26 is 'betting category' which is for the betting category sections
        ActivityRule _BettingCategoryActivityRule = ActivityRuleIM.ReadRule(26);
        //element rule 3046 is 'betting option' which is for selecting the betting option
        ElementRule _SelectBettingOptionElementRule = ElementRuleIM.ReadRule(3046);
        //element rule 3044 is 'sport event start time' which is for getting the start time for each game
        ElementRule _GetGameStartTimeElementRule = ElementRuleIM.ReadRule(3044);
        //element rule 3048 is 'select betting options section' which is for selecting all the expandsable sections in the betting options page
        ElementRule _SelectBettingOptionSectionElementRule = ElementRuleIM.ReadRule(3048);

        ActivityRule _BetSlipActivityRule = ActivityRuleIM.ReadRule(27);
        ElementRule _StakeInputElementRule = ElementRuleIM.ReadRule(3049);
        ElementRule _SportBetApproveOddsChangeElementRule = ElementRuleIM.ReadRule(3050);
        ElementRule _SportBetPlaceMultiBetElementRule = ElementRuleIM.ReadRule(3051);
        ElementRule _SportBetConfirmSportBetElementRule = ElementRuleIM.ReadRule(3052);
        ElementRule _Buttons2ElementRule = ElementRuleIM.ReadRule(1029);
        ElementRule _SportGameBackButtonElementRule = ElementRuleIM.ReadRule(3053);
        ElementRule _BetSlipWarningMessageElementRule = ElementRuleIM.ReadRule(3054);
        ElementRule _ClearBetSlipElementRule = ElementRuleIM.ReadRule(3055);
        ElementRule _HamburgerMenuElementRule = ElementRuleIM.ReadRule(2041);
        ElementRule _SportPageHeadingElementRule = ElementRuleIM.ReadRule(3056);
        ElementRule _RemoveSportBetItemElementRule = ElementRuleIM.ReadRule(3057);
        ElementRule _SportBetSlipTabOptionElementRule = ElementRuleIM.ReadRule(3058);
        ElementRule _SportBetSlipShowAllToggleElementRule = ElementRuleIM.ReadRule(3059);

        public BettingOrchestrator(BabyDriver p_driver)
        {
            _babyDriver = p_driver;
        }


        private void InitialiseObjects()
        {
            _waitingForStreamsToComplete = false;
            _workingGameTypes = new List<GameType>();
            _workingGameTypeEvents = new Dictionary<GameType, List<EventType>>();
            _workingEventGames = new Dictionary<EventType, List<EventGame>>();
            _workingGameBettingCategories = new Dictionary<EventGame, List<BettingCategory>>();
            _workingBettingCategoryOptions = new Dictionary<BettingCategory, List<BettingOption>>();

        }

        private void ValidateResources()
        {
            try
            {
                var baseDir = AppDomain.CurrentDomain.BaseDirectory ?? Directory.GetCurrentDirectory();
                var wavDir = Path.Combine(baseDir, "wav");

                if (!Directory.Exists(wavDir))
                {
                    Directory.CreateDirectory(wavDir);
                }
                
            }
            catch (Exception ex)
            {
                SendErrorEmail(ex, "Error in ValidateResources");
            }
        }



        public void PerformMainJob(OperationConfig p_operationConfig)
        {
            try
            {
                InitialiseObjects();
                ValidateResources();
                ExecuteCycle(p_operationConfig);
            }
            catch (Exception ex)
            {
                // Log exception
                SendErrorEmail(ex);
            }
        }

    
        private void ExecuteCycle(OperationConfig p_operationConfig)
        {
            if (_waitingForStreamsToComplete)
                return;
            try
            {

                GoToHomePage(p_operationConfig);
                int MaxTopUpRetries = GetMaxTopUpRetries();
                double currentBalance = GetCurrentBalance(p_operationConfig);
                double minimumBetAmount = GetMinimumBetAmount();
                List<string> excludedBettingGameTypes = GetExcludedBettingGameTypes();
                List<string> excludedBettingEventTypes = GetExcludedBettingEventTypes();
                List<string> filteredBettingCategories = GetFilteredBettingCategories();

                int totalTopUpRetries = 0;
                while (currentBalance < minimumBetAmount && ++totalTopUpRetries <= MaxTopUpRetries)
                {
                    MiscHelper.SpeakText($"Your balance is {currentBalance} dollars. It needs to be {minimumBetAmount}. Please top up!", VoiceGender.Female);
                    SendTopUpEmail(currentBalance, minimumBetAmount);
                    Thread.Sleep(TimeSpan.FromMinutes(5));
                    currentBalance = GetCurrentBalance(p_operationConfig);

                }
                _maxStreams = GetMaxStreams(currentBalance, minimumBetAmount);
                if (currentBalance < minimumBetAmount) return;
                MiscHelper.SpeakText($"Your balance is {currentBalance} dollars. Lets roll!", VoiceGender.Male);
                SendCurrentBalanceEmail(currentBalance);
                //element rule 1026 is 'Buttons' which is for the 'Sports' button
                var effectiveElementRule = ElementRuleIM.ReadRule(1026);
                var driverResult = _babyDriver.PerformElementRule(null, effectiveElementRule, "sports", null, null, p_operationConfig);
                if (!driverResult.IsSuccess)
                {
                    MiscHelper.SpeakText($"Failed to navigate to sports page!", VoiceGender.Female);
                    EmailHelper.SendEmail("LearnMe - Failed to navigate to sports page", driverResult.ErrorMessage, GetScreenShot());
                }
                _babyDriver.SuspendTillTimeout(15);
                ExecuteBetSelectionLoop(excludedBettingGameTypes, excludedBettingEventTypes, filteredBettingCategories, p_operationConfig);
                MiscHelper.SpeakText($"Completed collecting bet options. Commencing stream collation", VoiceGender.Male);

                _waitingForStreamsToComplete = true;
                var betDetails = GetFinalBetDetails(GetMaximumBettingOptionOdds(1.1));
                if (betDetails?.Count > 0)
                {
                    var betStreams = FinaliseStreams(betDetails, GetBettingStreamTargetOdds(1.5));
                    EmailCurrentBettingStreams(betStreams);
                    MiscHelper.SpeakText($"Stream collation Completed. Activating {betStreams.Count} streams.", VoiceGender.Male);
                    ActivateStreams(betStreams, currentBalance, p_operationConfig);
                }
                else
                {
                    MiscHelper.SpeakText($"Stream collation Completed. No approriate bet options found.", VoiceGender.Male);
                }
            }
            catch (Exception ex)
            {
                MiscHelper.SpeakText($"Unhandled exception during execution cycle. Messge : {ex.Message}", VoiceGender.Female);

                SendErrorEmail(ex, "Error in ExecuteCycle");
            }
        }


        private void ExecuteBetSelectionLoop(List<string> p_excludedBettingGameTypes, List<string> p_excludedBettingEventTypes, List<string> p_filteredBettingCategories,
            OperationConfig p_operationConfig)
        {
            bool satisfied = false;
            // element rule 3047 is 'starting soon - game types' which is for the all the game type buttons / tabs
            GameType selectedGameType = null;
            EventType selectedEventType = null;
            EventGame selectedEventGame = null;
            while (!satisfied)
            {
                bool isNeedToReloadGameTypes = true;
                if (selectedGameType != null && !selectedGameType.IsProcessed)
                {
                    var driverResult = _babyDriver.PerformElementRule(null, _SportGameBackButtonElementRule, null, null, null, p_operationConfig);
                    if (!driverResult.IsSuccess)
                    {
                        EmailHelper.SendEmail("LearnMe - Failed to select back button: " + selectedEventGame.Name, driverResult.ErrorMessage);

                    }
                    else
                    {
                        isNeedToReloadGameTypes = false;
                        _babyDriver.SuspendTillTimeout(4);
                    }
                }
                var processEventResult = FetchAndProcessEventGames(p_operationConfig, _SelectGameTypeElementRule, _GetGameStartTimeElementRule, _EventTypeActivityRule,
                    _EventGameActivityRule, _SelectGameElementRule, isNeedToReloadGameTypes, p_excludedBettingGameTypes, p_excludedBettingEventTypes);
                if (processEventResult != null)
                {
                    selectedGameType = processEventResult.Item1;
                    selectedEventType = processEventResult.Item2;
                    selectedEventGame = processEventResult.Item3;
                    ProcessBettingOptionsForSelectedGame(p_operationConfig, _BettingCategoryActivityRule, _SelectBettingOptionElementRule,
                        _SelectBettingOptionSectionElementRule, selectedEventGame, p_filteredBettingCategories);
                }
                RefreshCollectionStatus();
                satisfied = _totalGamesProcessed >= 40 || (_workingGameTypes.Count > 0 && !_workingGameTypes.Any(x=>!x.IsProcessed)) || _workingGameTypes.Count(x => x.IsProcessed) >= 7;
                MiscHelper.SpeakText($"total of {_totalGamesProcessed} games processed. {40 - _totalGamesProcessed} remaining.");
                if (!satisfied)
                {
                    MiscHelper.SpeakText($"total of {_workingGameTypes.Count(x => x.IsProcessed)} game types processed. {7 - _workingGameTypes.Count(x => x.IsProcessed)} remaining.");
                }
            }
        }



        private Tuple<GameType, EventType, EventGame> FetchAndProcessEventGames(OperationConfig p_operationConfig, ElementRule p_selectGameTypeElementRule,
            ElementRule p_getGameStartTimeElementRule, ActivityRule p_eventTypeActivityRule, ActivityRule p_eventGameActivityRule,
            ElementRule p_selectGameElementRule, bool p_isNeedToReloadGameTypes, List<string> p_excludedBettingGameTypes, List<string> p_excludedBettingEventTypes)
        {

            Tuple<GameType, EventType, EventGame> r_selectedEventGame = null;
            try
            {
                DriverResult driverResult = null;
                if (p_isNeedToReloadGameTypes)
                {
                    LoggingHelper.LogMessage("Navigating to Starting Soon - 12 Hours page");
                    if (!GoToStartingSoon12HourPage(p_operationConfig))
                    {
                        return null;
                    }

                    // Add any new game types to the working list if they don't already exist.
                    if (_workingGameTypes.Count == 0)
                    {
                        ValidateWorkingGameTypes(GetUpcomingGameTypes(p_excludedBettingGameTypes, p_operationConfig));
                    }
                }
                var gameType = _workingGameTypes.FirstOrDefault(x => !x.IsProcessed);

                if (gameType != null)
                {
                    LoggingHelper.LogMessage("Selecting game type: " + gameType.Name);
                    driverResult = _babyDriver.PerformElementRule(null, p_selectGameTypeElementRule, gameType.Name, null, null, p_operationConfig, 12);
                    if (!driverResult.IsSuccess)
                    {
                        EmailHelper.SendEmail("LearnMe - Failed to select game type: " + gameType.Name, driverResult.ErrorMessage);
                        gameType.IsProcessed = true;
                        return null;
                    }
                    _babyDriver.SuspendTillTimeout(5);
                    if (!_workingGameTypeEvents.ContainsKey(gameType) || _workingGameTypeEvents[gameType].Count == 0)
                    {
                        ValidateWorkingGameTypeEvents(gameType, GetEventTypes(p_eventTypeActivityRule, p_excludedBettingEventTypes, p_operationConfig));
                    }
                    if (!_workingGameTypeEvents.ContainsKey(gameType))
                    {
                        LoggingHelper.LogMessage("no event(s) for game type found");
                        gameType.IsProcessed = true;
                        return null;
                    }
                    var eventType = _workingGameTypeEvents[gameType].FirstOrDefault(x => !x.IsProcessed);
                    if (eventType != null)
                    {
                        LoggingHelper.LogMessage("Selecting event type: " + eventType.Name);
                        var eventTypeScopeElement = _babyDriver.ProcessActivityRuleScope(null, p_eventTypeActivityRule, eventType.Name, null);
                        if (eventTypeScopeElement == null)
                        {
                            EmailHelper.SendEmail($"unable to locate scope for event type {eventType.Name}");
                            eventType.IsProcessed = true;
                            return null;
                        }
                        if (!_workingEventGames.ContainsKey(eventType) || _workingEventGames[eventType].Count == 0)
                        {
                            ValidateWorkingEventGames(eventType, GetEventGames(eventTypeScopeElement, p_eventGameActivityRule, p_getGameStartTimeElementRule, p_operationConfig));
                        }
                        if (!_workingEventGames.ContainsKey(eventType))
                        {
                            LoggingHelper.LogMessage("no game(s) for event type found");
                            eventType.IsProcessed = true;
                            return null;
                        }
                        var eventGame = _workingEventGames[eventType].FirstOrDefault(x => !x.IsProcessed);
                        if (eventGame != null)
                        {
                            try
                            {
                                LoggingHelper.LogMessage("Selecting event game: " + eventGame.Name);
                                driverResult = _babyDriver.PerformElementRule(eventTypeScopeElement, p_selectGameElementRule, eventGame.Name, null, null, p_operationConfig);
                                if (!driverResult.IsSuccess)
                                {
                                    EmailHelper.SendEmail("LearnMe - Failed to select game: " + eventGame.Name, driverResult.ErrorMessage);
                                }
                                else
                                {
                                    r_selectedEventGame = new Tuple<GameType, EventType, EventGame>(gameType, eventType, eventGame);
                                }
                            }
                            catch (Exception e)
                            {
                                SendErrorEmail(e);
                            }
                        }
                        else
                        {
                            eventType.IsProcessed = true;
                        }

                    }
                    else
                    {
                        gameType.IsProcessed = true;
                    }

                }
            }
            catch (Exception ex)
            {
                SendErrorEmail(ex);
            }
            return r_selectedEventGame;
        }

        private void ProcessBettingOptionsForSelectedGame(OperationConfig p_operationConfig, ActivityRule bettingCategoryActivityRule,
            ElementRule selectBettingOptionElementRule, ElementRule selectBettingOptionSectionElementRule, EventGame selectedEventGame, List<string> p_filteredCategories)
        {
            try
            {
                _babyDriver.SuspendTillTimeout(10);
                ExpandAllBettingOptionSections(selectBettingOptionSectionElementRule, p_operationConfig);
                ValidateWorkingGameBettingCategories(selectedEventGame, GetBettingCategories(bettingCategoryActivityRule, p_filteredCategories, p_operationConfig));
                if (!_workingGameBettingCategories.ContainsKey(selectedEventGame))
                {
                    selectedEventGame.IsProcessed = true;
                    return;
                }
                foreach (var bettingCategory in _workingGameBettingCategories[selectedEventGame])
                {
                    try
                    {
                        if (bettingCategory.IsProcessed) continue;
                        var bettingCategoryScopeElement = _babyDriver.ProcessActivityRuleScope(null, bettingCategoryActivityRule, bettingCategory.Name, null);
                        if (bettingCategoryScopeElement == null)
                        {
                            EmailHelper.SendEmail($"unable to locate scope for betting category {bettingCategory.Name}");
                            bettingCategory.IsProcessed = true;
                            continue;
                        }
                        ValidateBettingCategoryOptions(bettingCategory, GetBettingOptions(bettingCategoryScopeElement, selectBettingOptionElementRule, p_operationConfig));
                        if (!_workingBettingCategoryOptions.ContainsKey(bettingCategory))
                        {
                            bettingCategory.IsProcessed = true;
                            continue;
                        }
                        foreach (var bettingOption in _workingBettingCategoryOptions[bettingCategory])
                        {
                            if (bettingOption.IsProcessed) continue;
                            if (!string.IsNullOrEmpty(bettingOption?.Name))
                            {
                                var nameBits = bettingOption.Name.Trim().Split(' ');

                                bettingOption.Odds = ConversionHelper.ObjToDouble(nameBits.LastOrDefault());
                            }
                            bettingOption.IsProcessed = true;
                        }
                    }
                    catch (Exception ex)
                    {
                        SendErrorEmail(ex);
                    }
                    bettingCategory.IsProcessed = true;
                }
            }
            catch (Exception ex)
            {
                SendErrorEmail(ex);
            }
            selectedEventGame.IsProcessed = true;
        }


        private void ExpandAllBettingOptionSections(ElementRule p_selectBettingOptionSectionElementRule, OperationConfig p_operationConfig)
        {
            try
            {
                _babyDriver.PerformElementRule(null, p_selectBettingOptionSectionElementRule, null, null, null, p_operationConfig, null, SelectionTypeEnum.All);
                _babyDriver.PerformElementRule(null, _SportBetSlipShowAllToggleElementRule, null, null, null, p_operationConfig, null, SelectionTypeEnum.All);

            }
            catch (Exception ex)
            {
                SendErrorEmail(ex, "Error in ExpandAllBettingOptionSections");
            }

        }


        private void ValidateBettingCategoryOptions(BettingCategory bettingCategory, IList<BettingOption> bettingOptions)
        {
            if (_workingBettingCategoryOptions == null)
            {
                _workingBettingCategoryOptions = new Dictionary<BettingCategory, List<BettingOption>>();
            }
            foreach (var bettingOption in bettingOptions)
            {
                if (string.IsNullOrEmpty(bettingOption?.Name))
                    continue;
                if (!_workingBettingCategoryOptions.ContainsKey(bettingCategory))
                {
                    _workingBettingCategoryOptions.Add(bettingCategory, bettingOptions.ToList());
                }
                else
                {
                    if (!_workingBettingCategoryOptions[bettingCategory].Any(o =>
                        !string.IsNullOrEmpty(o?.Name) &&
                        string.Equals(o.Name, bettingOption.Name, StringComparison.OrdinalIgnoreCase)))
                    {
                        _workingBettingCategoryOptions[bettingCategory].Add(bettingOption);
                    }
                }
            }
        }

        private void ValidateWorkingGameBettingCategories(EventGame selectedEventGame, IList<BettingCategory> bettingCategories)
        {
            if (_workingGameBettingCategories == null)
            {
                _workingGameBettingCategories = new Dictionary<EventGame, List<BettingCategory>>();
            }
            foreach (var bettingCategory in bettingCategories)
            {
                if (string.IsNullOrEmpty(bettingCategory?.Name))
                    continue;
                if (!_workingGameBettingCategories.ContainsKey(selectedEventGame))
                {
                    _workingGameBettingCategories.Add(selectedEventGame, bettingCategories.ToList());
                }
                else
                {
                    if (!_workingGameBettingCategories[selectedEventGame].Any(b =>
                        !string.IsNullOrEmpty(b?.Name) &&
                        string.Equals(b.Name, bettingCategory.Name, StringComparison.OrdinalIgnoreCase)))
                    {
                        _workingGameBettingCategories[selectedEventGame].Add(bettingCategory);
                    }
                }
            }
        }

        private void ValidateWorkingEventGames(EventType eventType, List<EventGame> eventGames)
        {
            if (_workingEventGames == null)
            {
                _workingEventGames = new Dictionary<EventType, List<EventGame>>();
            }
            foreach (var eventGame in eventGames)
            {
                if (string.IsNullOrEmpty(eventGame?.Name))
                    continue;
                if (!_workingEventGames.ContainsKey(eventType))
                {
                    _workingEventGames.Add(eventType, eventGames);
                }
                else
                {
                    if (!_workingEventGames[eventType].Any(g =>
                        !string.IsNullOrEmpty(g?.Name) &&
                        string.Equals(g.Name, eventGame.Name, StringComparison.OrdinalIgnoreCase)))
                    {
                        _workingEventGames[eventType].Add(eventGame);
                    }
                }
            }
        }

        private void ValidateWorkingGameTypes(IList<GameType> gameTypes)
        {
            if (_workingGameTypes == null)
            {
                _workingGameTypes = new List<GameType>();
            }
            foreach (var gameType in gameTypes)
            {
                if (string.IsNullOrEmpty(gameType?.Name))
                    continue;

                bool exists = _workingGameTypes.Any(g =>
                    !string.IsNullOrEmpty(g?.Name) &&
                    string.Equals(g.Name, gameType.Name, StringComparison.OrdinalIgnoreCase));

                if (!exists)
                {
                    _workingGameTypes.Add(gameType);
                }
            }
        }

        private void ValidateWorkingGameTypeEvents(GameType p_gameType, List<EventType> p_eventTypes)
        {
            if (_workingGameTypeEvents == null)
            {
                _workingGameTypeEvents = new Dictionary<GameType, List<EventType>>();
            }
            foreach (var eventType in p_eventTypes)
            {
                if (string.IsNullOrEmpty(eventType?.Name))
                    continue;
                if (!_workingGameTypeEvents.ContainsKey(p_gameType))
                {
                    _workingGameTypeEvents.Add(p_gameType, p_eventTypes);
                }
                else
                {
                    if (!_workingGameTypeEvents[p_gameType].Any(e =>
                        !string.IsNullOrEmpty(e?.Name) &&
                        string.Equals(e.Name, eventType.Name, StringComparison.OrdinalIgnoreCase)))
                    {
                        _workingGameTypeEvents[p_gameType].Add(eventType);
                    }
                }
            }
        }


        private void GoToHomePage(OperationConfig p_operationConfig)
        {
            var homePageActivity = ActivityIM.GetActivity(new ActivityItemContextIdentifier { ActivityId = 41 });
            homePageActivity.EffectiveActivity.FunctionalData = new ActivityFunctionalData();
            var genericExecutionDetail = new ExecutionDetail() { ExecutionMode = ExecutionModeEnum.Normal };


            homePageActivity.InitialiseActions();
            var driverResult = _babyDriver.PerformActivity(null, homePageActivity, null, genericExecutionDetail, p_operationConfig);
            if (!driverResult.IsSuccess)
            {
                EmailHelper.SendEmail("LearnMe - Failed to navigate to home page", driverResult.ErrorMessage);
            }
        }

        private bool GoToStartingSoon12HourPage(OperationConfig p_operationConfig)
        {
            ElementRule effectiveElementRule = null;
            DriverResult driverResult = null;
            // check if we are not on 'starting soon' page
            string sportPageHeading = GetSportPageHeading(p_operationConfig);
            if (sportPageHeading != "starting soon")
            {
                // if not, then navigate there
                //expand hanburger menu, if it exists               
                _babyDriver.PerformElementRule(null, _HamburgerMenuElementRule, "hamburger menu", null, null, p_operationConfig);
                //go to starting soon
                effectiveElementRule = ElementRuleIM.ReadRule(2042);
                driverResult = _babyDriver.PerformElementRule(null, effectiveElementRule, "starting soon", null, null, p_operationConfig, 3);
                if (!driverResult.IsSuccess)
                {
                    EmailHelper.SendEmail("LearnMe - Failed to navigate to Starting Soon page", driverResult.ErrorMessage);
                    return false;
                }
                _babyDriver.SuspendTillTimeout(7);
            }

            // go to 12 hr page
            //element rule 3042 is 'starting soon times' which is for the '12 hours' button
            effectiveElementRule = ElementRuleIM.ReadRule(3042);
            driverResult = _babyDriver.PerformElementRule(null, effectiveElementRule, "12 hours", null, null, p_operationConfig);
            if (!driverResult.IsSuccess)
            {
                EmailHelper.SendEmail("LearnMe - Failed to navigate to Starting Soon - 12 Hours page", driverResult.ErrorMessage);
                return false;
            }
            _babyDriver.SuspendTillTimeout(5);
            return true;

        }


        private IList<GameType> GetUpcomingGameTypes(List<string> p_excludedBettingGameTypes, OperationConfig p_operationConfig)
        {
            IList<GameType> gameTypes = new List<GameType>();
            //element rule 3047 is 'starting soon - game types' which is for the all the game type buttons/tabs
            var effectiveElementRule = ElementRuleIM.ReadRule(3047);

            var elementRuleResult = _babyDriver.GetAllIdentifiersForElementRule(null, effectiveElementRule, null, null, p_operationConfig);
            if (elementRuleResult?.DataListResult != null)
            {
                foreach (var dataListItem in elementRuleResult.DataListResult)
                {
                    if (dataListItem.ElementIdentifierDetail.ElementIdentifier != null
                        && !p_excludedBettingGameTypes.Any(x => dataListItem.ElementIdentifierDetail.ElementIdentifier.ToLower().Contains(x.ToLower())))
                    {
                        gameTypes.Add(new GameType
                        {
                            Name = dataListItem.ElementIdentifierDetail.ElementIdentifier
                        });
                    }
                }
            }
            return gameTypes;
        }

        private List<EventType> GetEventTypes(ActivityRule p_activityRule, List<string> p_excludedBettingEventTypes, OperationConfig p_operationConfig)
        {
            List<EventType> eventTypes = new List<EventType>();
            var activityRuleResult = _babyDriver.GetIdentifiersForActivityRule(null, p_activityRule);
            if (activityRuleResult != null)
            {
                foreach (var identifier in activityRuleResult.Where(x => !string.IsNullOrEmpty(x)
                 && !p_excludedBettingEventTypes.Any(e => x.ToLower().Contains(e.ToLower()))))
                {
                    eventTypes.Add(new EventType
                    {
                        Name = identifier
                    });
                }
            }
            return eventTypes;
        }

        private List<EventGame> GetEventGames(InteractionCapsule p_parentScope, ActivityRule p_activityRule, ElementRule p_getGameStartTimeElementRule, OperationConfig p_operationConfig)
        {
            List<EventGame> eventGames = new List<EventGame>();

            var activityRuleResult = _babyDriver.GetIdentifiersForActivityRule(p_parentScope, p_activityRule);
            if (activityRuleResult != null)
            {
                foreach (var identifier in activityRuleResult.Where(x => x.ToLower().StartsWith("event participants")))
                {

                    InteractionCapsule effectiveScopeElement = _babyDriver.ProcessActivityRuleScope(p_parentScope, p_activityRule, identifier);
                    if (effectiveScopeElement != null)
                    {
                        var elementRuleResult = _babyDriver.GetAllIdentifiersForElementRule(effectiveScopeElement, p_getGameStartTimeElementRule, null, null, p_operationConfig);
                        if (elementRuleResult?.DataListResult?.Count > 0 && elementRuleResult.DataListResult[0].ElementIdentifierDetail.ElementIdentifier != null)
                        {
                            DateTime gameStartTime;
                            if (DateTime.TryParse(elementRuleResult.DataListResult[0].ElementIdentifierDetail.ElementIdentifier,
                                CultureInfo.InvariantCulture, DateTimeStyles.None, out gameStartTime))
                            {
                                if (gameStartTime < DateTime.Now || gameStartTime > DateTime.Now.AddHours(2.5))
                                {
                                    eventGames.Add(new EventGame
                                    {
                                        Name = identifier,
                                        StartTime = gameStartTime
                                        
                                    });
                                }
                            }
                        }
                    }
                }
            }
            return eventGames;
        }


        private IList<BettingCategory> GetBettingCategories(ActivityRule p_activityRule, List<string> p_filteredCategories, OperationConfig p_operationConfig)
        {
            IList<BettingCategory> bettingCategories = new List<BettingCategory>();
            _babyDriver.SuspendTillTimeout(5);
            var activityRuleResult = _babyDriver.GetIdentifiersForActivityRule(null, p_activityRule);
            if (activityRuleResult != null)
            {
                foreach (var identifier in activityRuleResult.Where(x => !string.IsNullOrEmpty(x)
                && p_filteredCategories.Any(e => x.ToLower().Contains(e.ToLower()))))
                {
                    bettingCategories.Add(new BettingCategory
                    {
                        Name = identifier
                    });
                }
            }
            return bettingCategories;
        }


        private IList<BettingOption> GetBettingOptions(InteractionCapsule p_parentScope, ElementRule p_ElementRule, OperationConfig p_operationConfig)
        {
            IList<BettingOption> bettingOptions = new List<BettingOption>();
            var elementRuleResult = _babyDriver.GetAllIdentifiersForElementRule(p_parentScope, p_ElementRule, null, null, p_operationConfig);
            if (elementRuleResult?.DataListResult != null)
            {
                foreach (var dataListItem in elementRuleResult.DataListResult)
                {
                    if (dataListItem.ElementIdentifierDetail.ElementIdentifier != null && dataListItem.ElementIdentifierDetail.ElementIdentifier.Trim().Contains(" "))
                    {
                        bettingOptions.Add(new BettingOption
                        {
                            Name = dataListItem.ElementIdentifierDetail.ElementIdentifier
                        });
                    }
                }
            }
            return bettingOptions;
        }


        private double GetMinimumBetAmount()
        {
            double minimumStreamAmount = 5;

            if (ConfigurationManager.AppSettings["MinimumStreamAmount"] != null)
            {
                minimumStreamAmount = ConversionHelper.ObjToDouble(ConfigurationManager.AppSettings["MinimumStreamAmount"]);
            }
            return minimumStreamAmount;
        }


        private int GetMaxStreams(double currentBalance, double minimumBetAmount)
        {
            int maxStreams = (int)(currentBalance / minimumBetAmount);
            if (ConfigurationManager.AppSettings["MaxStreams"] != null)
            {
                int configMaxStreams = ConversionHelper.ObjToInteger(ConfigurationManager.AppSettings["MaxStreams"]);
                if (configMaxStreams > 0)
                {
                    maxStreams = Math.Min(maxStreams, configMaxStreams);
                }
            }
            return maxStreams;
        }

        private double GetMaximumBettingOptionOdds(double p_defaultMaximumOdds)
        {
            double maxOdds = p_defaultMaximumOdds;
            if (ConfigurationManager.AppSettings["BetOptionOddsMaximum"] != null)
            {
                maxOdds = ConversionHelper.ObjToDouble(ConfigurationManager.AppSettings["BetOptionOddsMaximum"]);               
            }
            return maxOdds;
        }


        private double GetBettingStreamTargetOdds(double p_defaultTargetOdds)
        {
            double maxOdds = p_defaultTargetOdds;
            if (ConfigurationManager.AppSettings["BetStreamOddsTarget"] != null)
            {
                maxOdds = ConversionHelper.ObjToDouble(ConfigurationManager.AppSettings["BetStreamOddsTarget"]);  
            }
            return maxOdds;
        }

        private List<string> GetFilteredBettingCategories()
        {
            var filtered = new List<string>();
            try
            {
                var raw = ConfigurationManager.AppSettings["FilterBettingCategoryList"];
                if (string.IsNullOrWhiteSpace(raw))
                    return filtered;

                raw = raw.Trim();

                if (raw.StartsWith("["))
                {
                    // Deserialize JSON array into List<string> using DataContractJsonSerializer (available on .NET Standard 2.0)
                    var serializer = new System.Runtime.Serialization.Json.DataContractJsonSerializer(typeof(List<string>));
                    using (var ms = new System.IO.MemoryStream(System.Text.Encoding.UTF8.GetBytes(raw)))
                    {
                        var obj = serializer.ReadObject(ms) as List<string>;
                        if (obj != null)
                        {
                            filtered = obj
                                .Where(s => !string.IsNullOrWhiteSpace(s))
                                .Select(s => s.Trim())
                                .ToList();
                        }
                    }
                }
                else
                {
                    // Fallback: comma-separated values
                    filtered = raw
                        .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(s => s.Trim())
                        .Where(s => !string.IsNullOrEmpty(s))
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                SendErrorEmail(ex, "Error deserialising FilterBettingCategoryList");
                // return empty list on error
            }

            return filtered;
        }

        private List<string> GetExcludedBettingGameTypes()
        {
            var excluded = new List<string>();
            try
            {
                var raw = ConfigurationManager.AppSettings["ExcludeGameTypeList"];
                if (string.IsNullOrWhiteSpace(raw))
                    return excluded;

                raw = raw.Trim();

                if (raw.StartsWith("["))
                {
                    // Deserialize JSON array into List<string> using DataContractJsonSerializer (available on .NET Standard 2.0)
                    var serializer = new System.Runtime.Serialization.Json.DataContractJsonSerializer(typeof(List<string>));
                    using (var ms = new System.IO.MemoryStream(System.Text.Encoding.UTF8.GetBytes(raw)))
                    {
                        var obj = serializer.ReadObject(ms) as List<string>;
                        if (obj != null)
                        {
                            excluded = obj
                                .Where(s => !string.IsNullOrWhiteSpace(s))
                                .Select(s => s.Trim())
                                .ToList();
                        }
                    }
                }
                else
                {
                    // Fallback: comma-separated values
                    excluded = raw
                        .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(s => s.Trim())
                        .Where(s => !string.IsNullOrEmpty(s))
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                SendErrorEmail(ex, "Error deserialising ExcludeBettingCategoryList");
                // return empty list on error
            }

            return excluded;
        }

        private List<string> GetExcludedBettingEventTypes()
        {
            var excluded = new List<string>();
            try
            {
                var raw = ConfigurationManager.AppSettings["ExcludeEventTypeList"];
                if (string.IsNullOrWhiteSpace(raw))
                    return excluded;

                raw = raw.Trim();

                if (raw.StartsWith("["))
                {
                    // Deserialize JSON array into List<string> using DataContractJsonSerializer (available on .NET Standard 2.0)
                    var serializer = new System.Runtime.Serialization.Json.DataContractJsonSerializer(typeof(List<string>));
                    using (var ms = new System.IO.MemoryStream(System.Text.Encoding.UTF8.GetBytes(raw)))
                    {
                        var obj = serializer.ReadObject(ms) as List<string>;
                        if (obj != null)
                        {
                            excluded = obj
                                .Where(s => !string.IsNullOrWhiteSpace(s))
                                .Select(s => s.Trim())
                                .ToList();
                        }
                    }
                }
                else
                {
                    // Fallback: comma-separated values
                    excluded = raw
                        .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(s => s.Trim())
                        .Where(s => !string.IsNullOrEmpty(s))
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                SendErrorEmail(ex, "Error deserialising ExcludeBettingCategoryList");
                // return empty list on error
            }

            return excluded;
        }


        private int GetStreamBetAmount(double p_currentBalance, int p_totalStreams)
        {
            return (int)(p_currentBalance / p_totalStreams);
        }

        private int GetMaxTopUpRetries()
        {
            int maxTopUpRetries = 3;
            if (ConfigurationManager.AppSettings["MaxTopUpRetries"] != null)
            {
                maxTopUpRetries = ConversionHelper.ObjToInteger(ConfigurationManager.AppSettings["MaxTopUpRetries"]);
            }
            return maxTopUpRetries;
        }


        private double GetCurrentBalance(OperationConfig p_operationConfig)
        {
            double currentBalance = 0;
            var genericExecutionDetail = new ExecutionDetail() { ExecutionMode = ExecutionModeEnum.Normal };
            var accountInformationActivity = ActivityIM.GetActivity(new ActivityItemContextIdentifier { ActivityId = 46 });
            accountInformationActivity.EffectiveActivity.FunctionalData = new ActivityFunctionalData();
            ActivityScalarDataAction getCurrentBalanceAction = new ActivityScalarDataAction();
            getCurrentBalanceAction.ActionType = ActivityActionTypeEnum.ScalarData;
            getCurrentBalanceAction.ProcessMode = ProcessModeEnum.Read;
            getCurrentBalanceAction.SequenceNumber = 1;
            getCurrentBalanceAction.IsEnabled = true;
            getCurrentBalanceAction.ActionDataTag = new DataItemTag()
            {
                MyDataItem = new DataItem()
                {
                    ElementIdentifierDetail = new ElementIdentifierKey()
                    {
                        ElementIdentifier = "current balance"
                    }
                }
            };
            getCurrentBalanceAction.DataRequested.Add(new DataItemTag()
            {
                ElementRequestType = ElementRequestTypeEnum.Value,
                TagName = "AccountInformation.CurrentBalance",
                MyDataItem = new DataItem()
                {
                    ElementIdentifierDetail = new ElementIdentifierKey()
                    {
                        ElementIdentifier = "current balance"
                    }

                }
            });
            accountInformationActivity.EffectiveActivity.FunctionalData.ActionList = new SortedDictionary<long, ActivityAction>
                        {
                            { 1, getCurrentBalanceAction }
                        };

            //get current balance

            //refresh the page before getting current balance

            _babyDriver.ProcessInteractionRequest(new InteractionRequest()
            {
                RequestType = InteractionRequestTypeEnum.RefreshPage
            });

            accountInformationActivity.InitialiseActions();
            _babyDriver.PerformActivity(null, accountInformationActivity, null, genericExecutionDetail, p_operationConfig);
            ScalarData accountBalanceData = null;
            var accountBalancetDataRequest = p_operationConfig.DataTagList.FirstOrDefault(x => x.TagName == "AccountInformation.CurrentBalance");
            if (accountBalancetDataRequest != null && accountBalancetDataRequest.ElementResponseType == ElementResponseTypeEnum.ValueResolved)
            {
                accountBalanceData = accountBalancetDataRequest.MyDataItem.DynamicDataValue;
            }
            if (accountBalanceData != null)
            {
                string currentBalanceText = accountBalanceData.TextValue;
                if (!string.IsNullOrEmpty(currentBalanceText))
                {
                    if (currentBalanceText.StartsWith("$"))
                    {
                        currentBalanceText = currentBalanceText.Substring(1);
                    }
                    currentBalance = ConversionHelper.ObjToDouble(currentBalanceText);
                }
            }

            return currentBalance;
        }


        private void SendTopUpEmail(double currentBalance, double minimumBetAmount)
        {
            string emailBody = $"""
                Your current balance is ${Math.Round(currentBalance, 2)}.<br/>
                You need to have ${Math.Round(minimumBetAmount, 2)}.</br><br/>
                Please top up your balance.
                """;

            EmailHelper.SendEmail(emailBody, "LearnMe - Topup Request", GetScreenShot());
        }

        private void SendCurrentBalanceEmail(double currentBalance)
        {
            string emailBody = $"""
                Your current balance is ${Math.Round(currentBalance, 2)}.<br/><br/>
                Good luck!.
                """;

            EmailHelper.SendEmail(emailBody, "LearnMe - Current Balance Notification", GetScreenShot());
        }

        private void SendErrorEmail(Exception ex, string message = null)
        {
            string emailBody = $"""
                Error occurred during processing<br/><br/>.
                Context: {(message == null ? "Unexpected error" : message)}<br/><br/>
                Exception details:<br/>

                Message: {ex.Message}<br/>
                Stack Trace: {ex.StackTrace}
                """;

            EmailHelper.SendEmail(emailBody, "LearnMe - Error Notification", GetScreenShot());
        }

        private void EmailCurrentBettingStreams(Dictionary<int, List<BetOptionFlatTable>> p_betStreams)
        {
            StringBuilder msgBuilder = new StringBuilder();
            msgBuilder.Append("Current Betting Streams:<br/><br/><br/>");
            foreach (var stream in p_betStreams)
            {
                msgBuilder.Append($"Stream {stream.Key}:<br/>");
                foreach (var betDetail in stream.Value)
                {
                    msgBuilder.Append($"&nbsp;&nbsp;Game Type: {betDetail.GameTypeName} | Event Type: {betDetail.EventTypeName} | Game: {betDetail.GameName} | Betting Category: {betDetail.BettingCategoryName} | Betting Option: {betDetail.BettingOptionName} | Odds: {betDetail.Odds}<br/>");
                }
                msgBuilder.Append($"<br/><br/>");

            }

            EmailHelper.SendEmail(msgBuilder.ToString(), "LearnMe - Finalised Betting Streams");
        }


        private void SendStreamActivatedEmail(int p_betStreamNumber, int p_stakeAmount, List<BetOptionFlatTable> p_ActivatedBets,
            bool isDoublesPlacedSuccessfully, long totalDoubles)
        {
            StringBuilder msgBuilder = new StringBuilder();

            msgBuilder.Append($"Stream {p_betStreamNumber}:<br/>");
            foreach (var betDetail in p_ActivatedBets.OrderBy(x=>x.StartTime))
            {
                msgBuilder.Append($"&nbsp;&nbsp;{betDetail.StartTime} : Game Type: {betDetail.GameTypeName} | Event Type: {betDetail.EventTypeName} | Game: {betDetail.GameName} | Betting Category: {betDetail.BettingCategoryName} | Betting Option: {betDetail.BettingOptionName} | Odds: {betDetail.Odds}<br/>");
            }
            if (isDoublesPlacedSuccessfully)
            {
                msgBuilder.Append($"<br/>Bet Type : Doubles<br/>Total Stake: ${p_stakeAmount  * totalDoubles}.00<br/>");
            }
            else
            {
                msgBuilder.Append($"<br/>Bet Type : Regular Multi<br/>Total Stake: ${p_stakeAmount}.00<br/>");
            }

            EmailHelper.SendEmail(msgBuilder.ToString(), "LearnMe - Activated Betting Stream");
        }


        private List<BetOptionFlatTable> GetFinalBetDetails(double p_maxBettingOptionOdds)
        {
            List<BetOptionFlatTable> betDetails = new List<BetOptionFlatTable>();
            foreach (var gameType in _workingGameTypes)
            {
                if (_workingGameTypeEvents.ContainsKey(gameType))
                {
                    foreach (var eventType in _workingGameTypeEvents[gameType])
                    {
                        if (_workingEventGames.ContainsKey(eventType))
                        {
                            foreach (var eventGame in _workingEventGames[eventType])
                            {
                                if (_workingGameBettingCategories.ContainsKey(eventGame))
                                {
                                    foreach (var bettingCategory in _workingGameBettingCategories[eventGame])
                                    {
                                        if (_workingBettingCategoryOptions.ContainsKey(bettingCategory))
                                        {
                                            foreach (var bettingOption in _workingBettingCategoryOptions[bettingCategory])
                                            {
                                                if (bettingOption.Odds >= 1 && bettingOption.Odds < p_maxBettingOptionOdds)
                                                {
                                                    betDetails.Add(new BetOptionFlatTable
                                                    {
                                                        GameTypeName = gameType.Name,
                                                        EventTypeName = eventType.Name,
                                                        StartTime = eventGame.StartTime.ToString("ddd dd/MM HH:mm"),
                                                        GameName = eventGame.Name,
                                                        BettingCategoryName = bettingCategory.Name,
                                                        BettingOptionName = bettingOption.Name,
                                                        Odds = bettingOption.Odds
                                                    });
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return betDetails.OrderBy(x => x.Odds).ToList();
        }



        // Pseudocode / Plan:
        // 1. Iterate over the available bet details and build streams as before.
        // 2. After finishing each pass (when resetting to streamId = 1), compute the current streamOdds
        //    for stream 1 as the product of all odds for the bet details already added to r_finalStreams[1].
        // 3. If the list is empty, set streamOdds to 1.0 so multiplication logic continues to work.
        // 4. Use LINQ Aggregate to compute the product safely, accounting for null items.
        private Dictionary<int, List<BetOptionFlatTable>> FinaliseStreams(List<BetOptionFlatTable> p_betDetails, double p_streamOddsTarget = 1.3)
        {
            Dictionary<int, List<BetOptionFlatTable>> r_finalStreams = null;
            if (p_betDetails != null)
            {
                r_finalStreams = new Dictionary<int, List<BetOptionFlatTable>>();
                int streamId = 1;
                r_finalStreams.Add(streamId, new List<BetOptionFlatTable>());
                double streamOdds = 1;
                double activeTargetOdds = 1.02;
                while (activeTargetOdds <= p_streamOddsTarget)
                {
                    foreach (var betDetail in p_betDetails.Where(x => !x.IsActivated).OrderBy(x=>x.Odds))
                    {
                        if (!r_finalStreams[streamId].Any(x => x.GameTypeName == betDetail.GameTypeName && x.EventTypeName == betDetail.EventTypeName
                         && x.GameName == betDetail.GameName))
                        {
                            var calcOdds = streamOdds * betDetail.Odds;
                            if (calcOdds > activeTargetOdds)
                            {
                                if (streamId >= _maxStreams)
                                {
                                    break;
                                }
                                ++streamId;
                                if (!r_finalStreams.ContainsKey(streamId))
                                {
                                    r_finalStreams.Add(streamId, new List<BetOptionFlatTable>());
                                }
                                if (r_finalStreams.TryGetValue(streamId, out var fStream) && fStream?.Count > 0)
                                {
                                    // Set streamOdds to the product of all odds in r_finalStreams[streamId]
                                    // Use Aggregate to multiply odds; handle potential null list items safely.
                                    streamOdds = fStream.Aggregate(1.0, (acc, b) => acc * (b?.Odds ?? 1.0));
                                }
                                else
                                {
                                    // No items in the first stream, reset to neutral multiplier
                                    streamOdds = 1.0;
                                }
                                if (streamOdds * betDetail.Odds < activeTargetOdds)
                                {
                                    r_finalStreams[streamId].Add(betDetail);
                                    betDetail.IsActivated = true;
                                    streamOdds *= betDetail.Odds;
                                }
                            }
                            else
                            {
                                r_finalStreams[streamId].Add(betDetail);
                                betDetail.IsActivated = true;
                                streamOdds = calcOdds;
                            }
                        }
                    }
                   
                    streamId = 1;
                    if (r_finalStreams.TryGetValue(streamId, out var firstStream) && firstStream?.Count > 0)
                    {
                        // Set streamOdds to the product of all odds in r_finalStreams[streamId]
                        // Use Aggregate to multiply odds; handle potential null list items safely.
                        streamOdds = firstStream.Aggregate(1.0, (acc, b) => acc * (b?.Odds ?? 1.0));
                    }
                    else
                    {
                        // No items in the first stream, reset to neutral multiplier
                        streamOdds = 1.0;
                    }
                    activeTargetOdds += 0.04;
                }
            }

            return r_finalStreams;
        }


        private void ActivateStreams(Dictionary<int, List<BetOptionFlatTable>> betStreams, double currentBalance, OperationConfig p_operationConfig)
        {
            LoggingHelper.LogMessage("Activating betting streams");
            DriverResult driverResult = null;
            int streamBetAmount = GetStreamBetAmount(currentBalance, betStreams.Count);
            int originalStreamBetAmount = streamBetAmount;
            MiscHelper.SpeakText($"stream bet amount is ${streamBetAmount}", VoiceGender.Male);

            InteractionCapsule betSlipScopeElement = null;

            foreach (var betStream in betStreams)
            {
                LoggingHelper.LogMessage($"Activating betting stream {betStream.Key}");

                List<BetOptionFlatTable> activatedBetOptions = new List<BetOptionFlatTable>();
                foreach (var betDetail in betStream.Value)
                {
                    try
                    {
                        // Serialize bet detail to a compact JSON string for logging
                        LoggingHelper.LogMessage($"Activating bet {SerializeBetDetail(betDetail)}");
                        if (!GoToStartingSoon12HourPage(p_operationConfig))
                        {
                            continue;
                        }
                        //select game type
                        driverResult = _babyDriver.PerformElementRule(null, _SelectGameTypeElementRule, betDetail.GameTypeName, null, null, p_operationConfig);
                        if (!driverResult.IsSuccess)
                        {
                            SendErrorEmail(new Exception(driverResult.ErrorMessage), $"Failed to select game type {betDetail.GameTypeName} for bet {SerializeBetDetail(betDetail)}");
                            continue;
                        }
                        _babyDriver.SuspendTillTimeout(5);
                        //select event type
                        var eventTypeScopeElement = _babyDriver.ProcessActivityRuleScope(null, _EventTypeActivityRule, betDetail.EventTypeName, null);
                        if (eventTypeScopeElement == null)
                        {
                            SendErrorEmail(new Exception("Failed to locate event type scope element"), $"Failed to locate event type scope element for event type {betDetail.EventTypeName} for bet {SerializeBetDetail(betDetail)}");
                            continue;
                        }
                        //select event game
                        driverResult = _babyDriver.PerformElementRule(eventTypeScopeElement, _SelectGameElementRule, betDetail.GameName, null, null, p_operationConfig);
                        if (!driverResult.IsSuccess)
                        {
                            SendErrorEmail(new Exception(driverResult.ErrorMessage), $"Failed to select game {betDetail.GameName} for bet {SerializeBetDetail(betDetail)}");
                            continue;
                        }
                        // this opens new page, so wait for page to load
                        _babyDriver.SuspendTillTimeout(7);
                        // expand all categories to make sure the target category and option are visible
                        ExpandAllBettingOptionSections(_SelectBettingOptionSectionElementRule, p_operationConfig);
                        var bettingCategoryScopeElement = _babyDriver.ProcessActivityRuleScope(null, _BettingCategoryActivityRule, betDetail.BettingCategoryName, null);
                        if (bettingCategoryScopeElement == null)
                        {
                            SendErrorEmail(new Exception("Failed to locate betting category scope element"), $"Failed to locate betting category scope element for betting category {betDetail.BettingCategoryName} for bet {SerializeBetDetail(betDetail)}");
                            continue;
                        }
                        //select the betting option
                        driverResult = _babyDriver.PerformElementRule(bettingCategoryScopeElement, _SelectBettingOptionElementRule, betDetail.BettingOptionName, null, null, p_operationConfig);
                        if (!driverResult.IsSuccess)
                        {
                            SendErrorEmail(new Exception(driverResult.ErrorMessage), $"Failed to select betting option {betDetail.BettingOptionName} for bet {SerializeBetDetail(betDetail)}");
                            continue;
                        }
                        //check for warning message
                        if (BetSlipWarningMessageExists(betSlipScopeElement, p_operationConfig))
                        {
                            if (!RemoveBetSlipWarningMessage(betSlipScopeElement, p_operationConfig))
                            {
                                throw new Exception("Failed to remove bet slip warning message");
                            }
                        }
                        else
                        {
                            activatedBetOptions.Add(betDetail);
                        }
                    }
                    catch (Exception ex)
                    {
                        SendErrorEmail(ex, $"Error Activating Bet Option {SerializeBetDetail(betDetail)}");
                        MiscHelper.SpeakText($"stream bet amount is ${streamBetAmount}", VoiceGender.Female);

                    }
                }
                LoggingHelper.LogMessage($"Placing bet for stream {betStream.Key}");

                bool isErrorDuringActivatingStream = false;
                // get bet slip scope element
                betSlipScopeElement = _babyDriver.ProcessActivityRuleScope(null, _BetSlipActivityRule, "multi", null);
                if (betSlipScopeElement == null)
                {
                    throw new Exception("Failed to locate bet slip scope element");
                }
                //switch to formula tab and check if doubles option is available.
                //if available, determine the stake amount for the stream and enter stake amount, otherwise use the multi tab and place bet there
                bool isDoublesPlacedSuccessfully = false;
                long totalDoubles = 0;
                driverResult = _babyDriver.PerformElementRule(betSlipScopeElement, _SportBetSlipTabOptionElementRule, "formula", null, null, p_operationConfig);
                if (driverResult.IsSuccess)
                {
                    _babyDriver.SuspendTillTimeout(5);
                    var elementRuleResult = _babyDriver.GetAllIdentifiersForElementRule(betSlipScopeElement, _StakeInputElementRule, null, null, p_operationConfig);
                    if (elementRuleResult?.DataListResult != null && elementRuleResult.DataListResult.Any(x => x.ElementIdentifierDetail.ElementIdentifier.ToLower() == "doubles"))
                    {
                        _babyDriver.SuspendTillTimeout(5);
                        elementRuleResult = _babyDriver.GetTotalIdentifiersForElementRule(betSlipScopeElement, _RemoveSportBetItemElementRule, null, null, p_operationConfig);
                        _babyDriver.SuspendTillTimeout(5);
                        if (elementRuleResult?.DataListResult?.Count() > 0)
                        {
                            totalDoubles = MiscHelper.GetTriangularNumber((long)elementRuleResult.DataListResult[0].ScalarValue.NumericValue.Value - 1);
                            streamBetAmount = streamBetAmount / (int)totalDoubles;
                            if (streamBetAmount > 0)
                            {
                                MiscHelper.SpeakText($"commencing doubles bet for stream {betStream.Key}", VoiceGender.Male);
                                //enter stake amount for the stream
                                if (p_operationConfig == null)
                                {
                                    p_operationConfig = new OperationConfig();
                                }
                                p_operationConfig.DataTagList = new List<DataItemTag>();
                                p_operationConfig.DataTagList.Add(new DataItemTag()
                                {
                                    MyDataItem = new DataItem()
                                    {
                                        ScalarValue = new ScalarData() { TextValue = streamBetAmount.ToString() },
                                    }
                                });

                                LoggingHelper.LogMessage($"Setting stake of {streamBetAmount}");
                                _babyDriver.SuspendTillTimeout(5);
                                driverResult = _babyDriver.PerformElementRule(betSlipScopeElement, _StakeInputElementRule, "doubles", null, null, p_operationConfig);
                                if (driverResult.IsSuccess)
                                {
                                    isDoublesPlacedSuccessfully = true;
                                }
                            }
                        }
                    }
                }
                if (!isDoublesPlacedSuccessfully)
                {
                    streamBetAmount = originalStreamBetAmount;
                    MiscHelper.SpeakText($"doubles bet not possible for stream {betStream.Key}. Using regular multi bet", VoiceGender.Male);
                    _babyDriver.SuspendTillTimeout(5);
                    driverResult = _babyDriver.PerformElementRule(betSlipScopeElement, _SportBetSlipTabOptionElementRule, "multi", null, null, p_operationConfig);
                    if (!driverResult.IsSuccess)
                    {
                        isErrorDuringActivatingStream = true;
                        SendErrorEmail(new Exception($"Failed to select multi tab for stream {betStream.Key}"));
                    }
                    else
                    {
                        //enter stake amount for the stream
                        if (p_operationConfig == null)
                        {
                            p_operationConfig = new OperationConfig();
                        }
                        p_operationConfig.DataTagList = new List<DataItemTag>();
                        p_operationConfig.DataTagList.Add(new DataItemTag()
                        {
                            MyDataItem = new DataItem()
                            {
                                ScalarValue = new ScalarData() { TextValue = streamBetAmount.ToString() },
                            }
                        });

                        _babyDriver.SuspendTillTimeout(5);
                        LoggingHelper.LogMessage($"Setting stake of {streamBetAmount}");
                        driverResult = _babyDriver.PerformElementRule(betSlipScopeElement, _StakeInputElementRule, null, null, null, p_operationConfig);
                        if (!driverResult.IsSuccess)
                        {
                            isErrorDuringActivatingStream = true;
                            SendErrorEmail(new Exception($"Failed to set stake for stream {betStream.Key}"));
                        }
                    }
                }
                if(!isErrorDuringActivatingStream)
                {
                    //accept odds change if it appears
                    _babyDriver.PerformElementRule(betSlipScopeElement, _SportBetApproveOddsChangeElementRule, "approve odds change", null, null, p_operationConfig, 3);
                    //place multi bet
                    LoggingHelper.LogMessage($"Placing bet for stream {betStream.Key} - step 1");
                    driverResult = _babyDriver.PerformElementRule(betSlipScopeElement, _SportBetPlaceMultiBetElementRule, "place bet", null, null, p_operationConfig, 3);
                    if (!driverResult.IsSuccess)
                    {
                        isErrorDuringActivatingStream = true;
                        SendErrorEmail(new Exception($"Failed to place bet for stream {betStream.Key}"));
                    }
                    else
                    {
                        //confirm multi bet
                        LoggingHelper.LogMessage($"Confirming bet for stream {betStream.Key} - step 2");
                        driverResult = _babyDriver.PerformElementRule(betSlipScopeElement, _SportBetConfirmSportBetElementRule, "confirm", null, null, p_operationConfig, 3);
                        if (!driverResult.IsSuccess)
                        {
                            isErrorDuringActivatingStream = true;
                            SendErrorEmail(new Exception($"Failed to confirm bet for stream {betStream.Key}"));
                        }
                        else
                        {
                            //close bet slip
                            driverResult = _babyDriver.PerformElementRule(betSlipScopeElement, _Buttons2ElementRule, "close", null, null, p_operationConfig, 3);
                            if (!driverResult.IsSuccess)
                            {
                                isErrorDuringActivatingStream = true;
                                SendErrorEmail(new Exception($"Failed to close bet slip for stream {betStream.Key}"));
                            }
                        }
                    }
                }
                    
                
                if (isErrorDuringActivatingStream)
                {
                    //clear bet slip
                    driverResult = _babyDriver.PerformElementRule(betSlipScopeElement, _ClearBetSlipElementRule, "clear bet slip", null, null, p_operationConfig, 3);
                    if (driverResult.IsSuccess)
                    {
                        EmailHelper.SendEmail($"Betting stream {betStream.Key} was not activated due to errors. The bet slip has been cleared. Please review the error notifications for details.",
                            "LearnMe - Betting Stream Activation Failed");
                        continue;
                    }
                    else
                    {
                        throw new Exception($"Failed to close bet slip for stream {betStream.Key} after error");
                    }
                }
                else
                {
                    MiscHelper.SpeakText($"stream {betStream.Key} sucessfully activated", VoiceGender.Male);

                    SendStreamActivatedEmail(betStream.Key, streamBetAmount, activatedBetOptions, isDoublesPlacedSuccessfully, totalDoubles);
                }
                _babyDriver.SuspendTillTimeout(4);
            }
        }

        private bool BetSlipWarningMessageExists(InteractionCapsule betSlipScopeElement, OperationConfig p_operationConfig)
        {
            return !string.IsNullOrEmpty(GetBetSlipWarningMessage(betSlipScopeElement, p_operationConfig));
        }

        private bool RemoveBetSlipWarningMessage(InteractionCapsule betSlipScopeElement, OperationConfig p_operationConfig)
        {
            bool r_isSuccessfullyRemoved = true;
            while (BetSlipWarningMessageExists(betSlipScopeElement, p_operationConfig))
            {
                //clear last bet 
                var driverResult = _babyDriver.PerformElementRule(betSlipScopeElement, _RemoveSportBetItemElementRule, "clear bet", null, null, p_operationConfig, 3, SelectionTypeEnum.Last);
                if (!driverResult.IsSuccess)
                {
                    r_isSuccessfullyRemoved = false;
                    break;
                }
            }

            return r_isSuccessfullyRemoved;
        }


        private string GetBetSlipWarningMessage(InteractionCapsule p_betSlipScopeElement, OperationConfig p_operationConfig)
        {
            string r_warningMessage = null;
            var elementRuleResult = _babyDriver.GetAllIdentifiersForElementRule(p_betSlipScopeElement, _BetSlipWarningMessageElementRule, null, null, p_operationConfig);
            if (elementRuleResult?.DataListResult?.Count > 0 && elementRuleResult.DataListResult[0].ElementIdentifierDetail.ElementIdentifier != null)
            {
                r_warningMessage = elementRuleResult.DataListResult[0].ElementIdentifierDetail.ElementIdentifier;
            }
            return r_warningMessage;
        }

        private string GetSportPageHeading(OperationConfig p_operationConfig)
        {
            string r_heading = null;
            var elementRuleResult = _babyDriver.GetAllIdentifiersForElementRule(null, _SportPageHeadingElementRule, null, null, p_operationConfig);
            if (elementRuleResult?.DataListResult?.Count > 0 && elementRuleResult.DataListResult[0].ElementIdentifierDetail.ElementIdentifier != null)
            {
                r_heading = elementRuleResult.DataListResult[0].ElementIdentifierDetail.ElementIdentifier.ToLower();
            }
            return r_heading;
        }


        private string SerializeBetDetail(BetOptionFlatTable betDetail)
        {
            if (betDetail == null) return "{}";

            string Escape(string s)
            {
                if (string.IsNullOrEmpty(s)) return string.Empty;
                return s
                    .Replace("\\", "\\\\")
                    .Replace("\"", "\\\"")
                    .Replace("\r", "\\r")
                    .Replace("\n", "\\n")
                    .Replace("\t", "\\t");
            }

            var sb = new StringBuilder();
            sb.Append('{');
            sb.AppendFormat("\"GameTypeName\":\"{0}\",", Escape(betDetail.GameTypeName));
            sb.AppendFormat("\"EventTypeName\":\"{0}\",", Escape(betDetail.EventTypeName));
            sb.AppendFormat("\"GameName\":\"{0}\",", Escape(betDetail.GameName));
            sb.AppendFormat("\"BettingCategoryName\":\"{0}\",", Escape(betDetail.BettingCategoryName));
            sb.AppendFormat("\"BettingOptionName\":\"{0}\",", Escape(betDetail.BettingOptionName));
            sb.AppendFormat("\"Odds\":{0}", betDetail.Odds.ToString(CultureInfo.InvariantCulture));
            sb.Append('}');
            return sb.ToString();
        }

        private void RefreshCollectionStatus()
        {
            _totalGamesProcessed = 0;
            foreach (var gameType in _workingGameTypes)
            {
                var totalProcessedGamesForGameType = 999999;
                if (!_workingGameTypeEvents.ContainsKey(gameType))
                {
                    //gameType.IsProcessed = false;
                    continue;
                }
                totalProcessedGamesForGameType = 0;
                foreach (var eventType in _workingGameTypeEvents[gameType])
                {
                    if (!_workingEventGames.ContainsKey(eventType))
                    {
                        // eventType.IsProcessed = false;
                        continue;
                    }
                    foreach (var eventGame in _workingEventGames[eventType])
                    {
                        if (!_workingGameBettingCategories.ContainsKey(eventGame))
                        {
                            // eventGame.IsProcessed = false;
                            continue;
                        }
                        foreach (var bettingCategory in _workingGameBettingCategories[eventGame])
                        {
                            if (!_workingBettingCategoryOptions.ContainsKey(bettingCategory))
                            {
                                //bettingCategory.IsProcessed = false;
                                continue;
                            }
                            bettingCategory.IsProcessed = _workingBettingCategoryOptions[bettingCategory].Count > 0 && !_workingBettingCategoryOptions[bettingCategory].Any(x => !x.IsProcessed);
                        }
                        eventGame.IsProcessed = _workingGameBettingCategories[eventGame].Count > 0 && !_workingGameBettingCategories[eventGame].Any(x => !x.IsProcessed);
                        if (eventGame.IsProcessed)
                        {
                            ++_totalGamesProcessed;
                            ++totalProcessedGamesForGameType;
                        }
                    }
                    if (!eventType.IsProcessed)
                    {
                        eventType.IsProcessed = _workingEventGames[eventType].Count() > 0 &&
                        (!_workingEventGames[eventType].Any(x => !x.IsProcessed) || _workingEventGames[eventType].Count(x => x.IsProcessed) > 7);
                        if(eventType.IsProcessed)
                        {
                            MiscHelper.SpeakText($"event type {eventType.Name} is processed", VoiceGender.Male);
                        }
                    }
                }
                if (!gameType.IsProcessed)
                {
                    gameType.IsProcessed = (_workingGameTypeEvents[gameType].Count() > 0 && !_workingGameTypeEvents[gameType].Any(x => !x.IsProcessed))
                    || totalProcessedGamesForGameType > 11;
                    if (gameType.IsProcessed)
                    {
                        MiscHelper.SpeakText($"game type {gameType.Name} is processed", VoiceGender.Male);
                    }
                }
            }
        }


        private string GetScreenShot()
        {
            string fileName = $"screenshot_{DateTime.Now:yyyyMMdd_HHmmss}.png";
            string filePath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                fileName
            );
            var driverResult = _babyDriver.GetScreenshot();
            if (driverResult.IsSuccess && driverResult.CapturedScreenShot != null)
            {
                ((OpenQA.Selenium.Screenshot)driverResult.CapturedScreenShot).SaveAsFile(filePath);
                return filePath;
            }
            return null;
        }
    }

}
