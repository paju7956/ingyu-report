// 상태 인터페이스
public interface IAbstractState
{
    void RequestHandle(Context cxt);
    string GetName(); // 상태 이름 반환
}

// ConcreteStateA
public class ConcreteStateA : IAbstractState
{
    public void RequestHandle(Context cxt)
    {
        Console.WriteLine("현재 상태: StateA");
    }

    public string GetName() => "StateA";
}

// ConcreteStateB
public class ConcreteStateB : IAbstractState
{
	public void RequestHandle(Context cxt)
	{
		Console.WriteLine("현재 상태: StateB → StateC로 전환");
		cxt.SetState(StateId.C);
	}

	public string GetName() => "StateB";
}

// ConcreteStateC
public class ConcreteStateC : IAbstractState
{
    private static readonly ConcreteStateC _instance = new ConcreteStateC();
    private ConcreteStateC() { }
    public static ConcreteStateC Instance => _instance;

    public void RequestHandle(Context cxt)
    {
        Console.WriteLine("현재 상태: StateC");
    }

    public string GetName() => "StateC";
}

// Context 클래스
public class Context
{
	private IAbstractState? _state;
	private readonly StateFactory _factory;

	public event Action<IAbstractState?, IAbstractState>? StateChanged; // (prev, next)

	public Context(StateFactory factory, IAbstractState? initialState = null)
	{
		_factory = factory;
		_state = initialState;
		if (_state != null)
		{
			StateChanged?.Invoke(null, _state);
		}
	}

	public void SetState(IAbstractState state)
	{
		var prev = _state;
		_state = state;
		StateChanged?.Invoke(prev, _state);
	}

	public void SetState(StateId stateId)
	{
		var next = _factory.Create(stateId);
		SetState(next);
	}

	public void Request()
	{
		if (_state == null)
		{
			Console.WriteLine("현재 설정된 상태가 없습니다. 상태를 먼저 설정하세요 (a/b/c).");
			return;
		}
		_state.RequestHandle(this);
	}
}

public enum StateId
{
	A,
	B,
	C
}

// 상태 생성 책임을 모은 팩토리
public class StateFactory
{
	private static readonly ConcreteStateA _stateA = new ConcreteStateA();
	private static readonly ConcreteStateB _stateB = new ConcreteStateB();

	public IAbstractState Create(StateId id) => id switch
	{
		StateId.A => _stateA,
		StateId.B => _stateB,
		StateId.C => ConcreteStateC.Instance,
		_ => throw new ArgumentOutOfRangeException(nameof(id))
	};
}

// 커맨드 패턴: Context에 수행할 작업을 객체로 캡슐화
public interface ICommand
{
	void Execute(Context context);
}

public class SetStateCommand : ICommand
{
	private readonly StateId _target;
	public SetStateCommand(StateId target) => _target = target;
	public void Execute(Context context) => context.SetState(_target);
}

public class RequestCommand : ICommand
{
	public void Execute(Context context) => context.Request();
}

// 실행 예시
class Program
{
	static void Main()
	{
		var factory = new StateFactory();
		Context context = new Context(factory);

		// 옵저버 등록: 상태 전환 로깅
		context.StateChanged += (prev, next) =>
		{
			if (prev == null)
			{
				Console.WriteLine($"[Observer] 초기 상태 설정: {next.GetName()}");
			}
			else
			{
				Console.WriteLine($"[Observer] 상태 변경 알림: {prev.GetName()} -> {next.GetName()}");
			}
		};

		// 인터랙티브 모드: 사용자 입력을 커맨드로 변환해 실행
		Console.WriteLine("명령을 입력하세요 (req/a/b/c/exit):");
		while (true)
		{
			Console.Write("> ");
			var input = Console.ReadLine();
			if (input is null) continue;

			if (input.Equals("exit", StringComparison.OrdinalIgnoreCase))
			{
				Console.Write("정말 종료할까요? (y/n): ");
				var confirm = Console.ReadLine();
				if (confirm != null && confirm.Equals("y", StringComparison.OrdinalIgnoreCase))
					break;
				Console.WriteLine("계속 실행합니다.");
				continue;
			}

			ICommand? cmd = input.ToLower() switch
			{
				"req" => new RequestCommand(),
				"a" => new SetStateCommand(StateId.A),
				"b" => new SetStateCommand(StateId.B),
				"c" => new SetStateCommand(StateId.C),
				_ => null
			};

			if (cmd is null)
			{
				Console.WriteLine("알 수 없는 명령입니다. req/a/b/c/exit 중 하나를 입력하세요.");
				continue;
			}

			cmd.Execute(context);
		}
	}
}
