using System.Collections.Generic;
using UnityEngine;

public class ModCargoDirector : ModMission
{
	private abstract class CargoVehicle
	{
		public int Id;

		public CargoBay CargoBay;

		public virtual Controllable UserInput => null;

		public virtual TrailerPhysics Trailer => null;

		public virtual VehicleAIInput AIInput => null;

		public abstract Transform Trans { get; }

		public abstract T GetComponent<T>() where T : MonoBehaviour;

		public static CargoVehicle CreateCargoVehicle(Mission mission, int idCargoVehicle, int idTractor = -1, bool aiDriven = false)
		{
			return null;
		}
	}

	private class CargoVehicleUser : CargoVehicle
	{
		protected Controllable userInput;

		public override Controllable UserInput => null;

		public override Transform Trans => null;

		public override T GetComponent<T>()
		{
			return null;
		}

		public CargoVehicleUser(int id, Mission mission)
		{
		}
	}

	private sealed class CargoVehicleTrailer : CargoVehicleUser
	{
		private TrailerPhysics trailer;

		public override TrailerPhysics Trailer => null;

		public CargoVehicleTrailer(int idTrailer, int idTractor, Mission mission)
		{
		}
	}

	private sealed class CargoVehicleAI : CargoVehicle
	{
		private VehicleAIInput aiInput;

		public override VehicleAIInput AIInput => null;

		public override Transform Trans => null;

		public override T GetComponent<T>()
		{
			return null;
		}

		public CargoVehicleAI(int id, Mission mission)
		{
		}
	}

	private sealed class CargoTransfer
	{
		public CargoItem CargoItem;

		public CargoVehicle StartVehicle;

		public CargoVehicle DestVehicle;

		public CargoVehicle MovingVehicle;

		public float DestLongitude;

		public float DestLatitude;

		public CargoTransfer(int id, string[] prms, ModCargoDirector director)
		{
		}

		public bool ExecuteTransfer(float maxDistDelta)
		{
			return false;
		}

		public bool CheckSameTransferVehicles(CargoTransfer otherTransfer)
		{
			return false;
		}
	}

	private enum Phase
	{
		NotStarted = 0,
		SendLoader = 10,
		WaitArrive = 40,
		WaitOpen = 80,
		WaitStartTransfer = 110,
		TransferItem0 = 120,
		TransferItemN = 160,
		LeaveLoader = 200,
		Ended = 250
	}

	public Path SpiderPath;

	public ChasePoint.RoutePoint[] LoaderPoints;

	[Space(5f)]
	public Path LeavePath;

	public float LeaveTimeFollow;

	private Mission mission;

	private CargoVehicle main;

	private CargoVehicle[] loaders;

	private List<CargoTransfer> itemTransfers;

	private int triggerStartCargoId;

	private List<int> triggerOperationIds;

	private Vector3 leaveDestination;

	private Phase phase;

	private float phaseAnim;

	private bool isFinal;

	private bool isHandledByUser;

	private PanelGame gamePanel;

	private const float DontAddCargoParam = 999f;

	private const float StartTransferFlag = -1000f;

	public override void PrepareBeforeMission(Mission mission, Mission.MsObj mo)
	{
	}

	private void OnDestroy()
	{
	}

	private void Update()
	{
	}

	private void UpdateHandledByUser()
	{
	}

	private void NextTriggerInHandledUpdate()
	{
	}

	private void UpdateWithAI()
	{
	}

	private void BeginBatchItemsTransfer()
	{
	}

	private CargoVehicle CompleteBatchItemsTransfer()
	{
		return null;
	}

	private void ChangedChekpointNotification(Checkpoint cp)
	{
	}

	private void EnableDisableAircraftControls(bool enable, bool onDestroy = false)
	{
	}

	private void ShowMessage(string title, string msg, float time = 100f)
	{
	}

	private void PlaySuccessSound()
	{
	}

	private void OnLoaderStopWait()
	{
	}

	private void OnLoaderArrived()
	{
	}
}
