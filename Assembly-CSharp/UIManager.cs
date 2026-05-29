using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class UIManager : MonoBehaviour
{
	[Serializable]
	public sealed class RewardedAdsContainer
	{
		[Space(5f)]
		public UITweener AfterRewardTweener;

		public UILabel AfterRewardLargeLabel;

		public UILabel AfterRewardSmallLabel;

		[Space(5f)]
		public GameObject Container;

		[Space(5f)]
		public GameObject SubContainerRewarded;

		public Vector4 PosRewarded;

		[Space(5f)]
		public GameObject SubContainerOnePack;

		public GameObject SubContainerCrtPack;

		public Vector4 PosPack;

		public UILabel CrtPackLabel;

		public UILabel RemainingLabel;

		public UILabel NumAdsLabel;

		public UILabel ButtonLabel;

		public UISprite LoadingBar;

		[Space(5f)]
		public GameObject InfoAdNetwork;

		public Vector4 PosInfoAd;

		public UILabel InfoAdNetworkLabel;

		[Space(5f)]
		public GameObject LogAdNetwork;

		public List<UILabel> LogAdNetworkLabels;

		public Transform ToggleLogBttn;

		public float BttnPosYCoinsMenu;

		public float BttnPosYEndMenu;

		private MenuBase menu;

		private float showAfterRewardTimer;

		private int showAfterRewardNumUpdates;

		private int crtLogIndex;

		public void ShowAfterReward(string largeText, string smallText)
		{
		}

		public void AfterRewardTweenCompleted(bool forceHide = false)
		{
		}

		public void Reposition(MenuBase menu, bool show, AdsSystem adsSystem)
		{
		}

		public bool RefreshMode(AdsSystem adsSystem, bool reset = false)
		{
			return false;
		}

		public void EnableDisableInfoAdsNetwork(string errorText)
		{
		}

		public void ToggleAdsNetworkLog()
		{
		}

		public void LogAdsNetworkEvent(string eventText)
		{
		}
	}

	private enum TypeAnalyticsClicks
	{
		Controls = 0,
		Settings = 1,
		Info = 2,
		Coins = 3,
		FreeFlight = 4,
		Missions = 5,
		Viewer = 6,
		RateNow = 7,
		RateLater = 8,
		RatedAlready = 9,
		None = 255
	}

	[CompilerGenerated]
	private sealed class _003CTestingOpeningMenus_003Ed__179 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UIManager _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CTestingOpeningMenus_003Ed__179(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CTransitionToNewMenu_003Ed__170 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UIManager _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CTransitionToNewMenu_003Ed__170(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	public bool TestMouseTouch;

	public bool ResetVersionKey;

	public float TestOpenLevelsMenu;

	public float TestOpenCoinsMenu;

	[Space(5f)]
	public FollowCams Cams;

	public MissionsManager MissionsMng;

	public AdsSystem AdsSystem;

	public RewardedAdsContainer RewardedAds;

	[Space(5f)]
	public PanelGame GamePanel;

	public PanelMenus MenusPanel;

	public UISprite BlackCover;

	public GameObject InitContainer;

	public UILabel InitLabel;

	public GameObject PrepRenderObject;

	[Space(5f)]
	public UIButtonMessage BackButton;

	public UILabel BackLabelLarge;

	public UILabel BackLabelSmall;

	public GameObject VersionUpdateInfo;

	public UILabel VersionLabel;

	public UILabel DeviceIdLabel;

	public UILabel OSLabel;

	public UISlider TimeScaleSlider;

	[Space(5f)]
	public MenuBaseMissions MissionsMenu;

	public MenuPauseMission PauseMissionMenu;

	public MenuEndMission EndMissionMenu;

	public MenuMap MapMenu;

	public MenuPrivacyPolicy PrivacyPolicyMenu;

	public MenuBriefing BriefingMenu;

	[Space(3f)]
	public MenuSettings SettingsMenu;

	public MenuControls ControlsMenu;

	public MenuInfo InfoMenu;

	public MenuCoins CoinsMenu;

	[Space(5f)]
	public ButtonsGroup MainBttns;

	public ButtonsGroup SelectMissionBttns;

	public ButtonsGroup PauseMissionBttns;

	public ButtonsGroup EndMissionBttns;

	public ButtonsGroup PrivacyPolicyBttns;

	[Space(5f)]
	public GameObject MessageQuit;

	public GameObject MessageRateQuit;

	public GameObject MessageRate;

	public int BeginRateAtMissionIdx;

	[Space(5f)]
	public GameObject MessageUnlock;

	public UILabel TitleMessageUnlock;

	public UILabel CostMessageUnlock;

	[Space(3f)]
	public GameObject MessageCantUnlock;

	public UILabel TitleMessageCantUnlock;

	public UILabel LabelMessageCantUnlock;

	[Space(3f)]
	public GameObject MessageReimburse;

	public UILabel ValueMessageReimburse;

	[Space(3f)]
	public GameObject MessageNoConsent;

	[Space(5f)]
	public GameObject OneTimeVersionInfo;

	[Space(5f)]
	public AudioClip ButtonSound;

	public float ButtonSoundVolumeSelf;

	[Space(3f)]
	public AudioClip RollerSound;

	public float RollerSoundVolumeSelf;

	[Space(3f)]
	public float SoundsPitch;

	[Space(5f)]
	public Color ImportantColor;

	public Color WarningColor;

	protected MenuBase crtMenu;

	protected MenuBase prevMenu;

	protected ButtonsGroup crtGroup;

	protected ButtonsGroup prevGroup;

	protected ButtonsGroup nextGroup;

	protected GameObject crtMessage;

	private AudioSource audioSrc;

	private float fadeOutTime;

	private bool isStarting;

	protected int toShowAds;

	private bool recentCalibrated;

	private bool dontExecTimeScaleEvent;

	private int rated;

	private const int RateOnQuit = 255;

	private int crtIdxDevSequence;

	private int[] devSequence;

	private const int SizeSequence = 7;

	private int analyticsNumStarts;

	private int analyticsNumRestarts;

	private string analyticsLastMission;

	private int analyticsAdsInters;

	private int analyticsAdsRewarded;

	private int analyticsAdsVideo;

	private char[] analyticsClicks;

	public const int StateMenuExternal = 100;

	private static readonly string VersionKey;

	private static readonly string GameRatedKey;

	public bool IsDeepFadeOut => false;

	protected MenuBase RelatedMenu => null;

	private void Awake()
	{
	}

	private string GetOSVersion(ref int osVersion)
	{
		return null;
	}

	private void Start()
	{
	}

	protected virtual void OneTimeInitMenus(string prevVersion, int osVersion)
	{
	}

	private void Update()
	{
	}

	public void Step0BlackScreen()
	{
	}

	public void Step1CleanupForNewMission()
	{
	}

	public void Step2AttachUIToMission(Mission mission)
	{
	}

	public void Step3StartNewMission(bool inGame)
	{
	}

	public void FadeOut(bool beforeNewMission)
	{
	}

	public bool IsMissionOfType(Mission.TypeGameplay typeOfMission)
	{
		return false;
	}

	public string GetCrtMissionCode()
	{
		return null;
	}

	public void PlayClickButtonSound()
	{
	}

	public void PlayRollerSound()
	{
	}

	public void SetNumWings(int crtNumWings, int totalNumWings = -1, int purchasedNumWings = -1)
	{
	}

	public bool RefreshRewardedAdsMode()
	{
		return false;
	}

	public void AfterAdShown(AdsSystem.AdType adType, int numWingsReward)
	{
	}

	public void AfterReimbursement(int numWingsReimbursed)
	{
	}

	public void SetAdsNetworkError(string errorText)
	{
	}

	public void LogAdsNetworkEvent(string eventText)
	{
	}

	public void ShowConsentMessage(GameObject sender)
	{
	}

	public void ShowMessageUnlock(string itemCategory, string itemName, int unlockCost)
	{
	}

	public void ShowMessageCantUnlock(string message)
	{
	}

	public void ShowMessageUseDependency(string message)
	{
	}

	public void ShowMessageReimburse(int unlockCost)
	{
	}

	public void SetUnitsMeasure(float sliderVal)
	{
	}

	public void SetUISidesOffset(float newSidesOffset)
	{
	}

	public virtual void UnlockFreeFlight()
	{
	}

	public virtual bool UseCustomItem(FFParamType itemType, string controllableName)
	{
		return false;
	}

	private void OnActivateSettings(int state)
	{
	}

	private void OnActivateControls(int state)
	{
	}

	private void OnActivateInfo(int state)
	{
	}

	private void OnActivateCoins(int state)
	{
	}

	private void OnActivateMissions(int state)
	{
	}

	private void OnActivatePauseMission(int state)
	{
	}

	private void OnActivateEndMission(int state)
	{
	}

	private void OnActivateMap(int state)
	{
	}

	private void OnActivatePrivacyPolicy(int state)
	{
	}

	private void OnActivateBriefing(int state)
	{
	}

	private void OnActivateNothing(int state)
	{
	}

	protected void GenericMenuActivation(int state, MenuBase menu, MenuBase fallbackMenu = null)
	{
	}

	public void ActivateCoins(bool notEnoughFunds)
	{
	}

	public void ActivateBriefing(Mission mission, bool populateOnly)
	{
	}

	private void OnReturnToRelatedMenu()
	{
	}

	protected void ExecuteStartMission(string missionCode, bool inGame = true)
	{
	}

	protected virtual void ExecuteStartMenuMission()
	{
	}

	private void OnPlay()
	{
	}

	private void OnStart()
	{
	}

	private void OnStartRegularMission(bool saveLastPlayed)
	{
	}

	private void OnPrivacyPolicy()
	{
	}

	public virtual void OnPause()
	{
	}

	private void OnResume()
	{
	}

	protected virtual void OnRestart()
	{
	}

	private void OnTimeScaleChanged(float sliderVal)
	{
	}

	private void OnUnlockOrSkip()
	{
	}

	private void OnGoToMissions()
	{
	}

	private void OnCalibrate()
	{
	}

	protected void OnGoToMainDirect()
	{
	}

	private void OnGoToMain()
	{
	}

	private void OnGet4AdsPack()
	{
	}

	private void OnGet6AdsPack()
	{
	}

	private void OnGet8AdsPack()
	{
	}

	private void OnGetAdsPack(int numWings, int numAds)
	{
	}

	protected virtual void OnReimburse()
	{
	}

	private void OnLogoClick()
	{
	}

	private void OnSideClick()
	{
	}

	public void AddDevSequenceItem(int item)
	{
	}

	private void OnAfterRewardTweenComplete()
	{
	}

	private void OnCloseOneTimeVersionInfo()
	{
	}

	private bool TryRate(bool missionSuccess)
	{
		return false;
	}

	private void OnRateNow()
	{
	}

	private void OnAlreadyRated()
	{
	}

	private void OnQuit()
	{
	}

	private void OnConfirmQuit()
	{
	}

	private void OnConfirmRateQuit()
	{
	}

	private void OnCloseMsg()
	{
	}

	private void OnShowAdsLog()
	{
	}

	private void GoToGame(bool toGame)
	{
	}

	private bool GoToMenu(MenuBase menu)
	{
		return false;
	}

	[IteratorStateMachine(typeof(_003CTransitionToNewMenu_003Ed__170))]
	private IEnumerator TransitionToNewMenu()
	{
		return null;
	}

	private void SetBackButtonFunction(MenuBaseMain menu)
	{
	}

	protected virtual string GetBackToMenuName()
	{
		return null;
	}

	protected virtual Color GetBackToMenuColor()
	{
		return default(Color);
	}

	protected bool GoToGroup(ButtonsGroup group)
	{
		return false;
	}

	private void EnableDisableGame(bool enable, bool inMainMenu = false)
	{
	}

	private void RecordClickForAnalytics(MenuBase menu)
	{
	}

	private void RecordClickForAnalytics(TypeAnalyticsClicks typeClick)
	{
	}

	private void SendFinalAnalytics()
	{
	}

	[IteratorStateMachine(typeof(_003CTestingOpeningMenus_003Ed__179))]
	private IEnumerator TestingOpeningMenus()
	{
		return null;
	}
}
