using System;

public interface IPowerState
{
    void PowerButtonPush(LaptopContext cxt);
    void TypeButtonPush();
}

public class OnState : IPowerState
{
    public void PowerButtonPush(LaptopContext cxt)
    {
        Console.WriteLine("노트북 전원 OFF");
        cxt.ChangeState(new OffState());
    }

    public void TypeButtonPush()
    {
        Console.WriteLine("키 입력");
    }

    public override string ToString()
    {
        return "노트북이 전원 ON 인 상태 입니다.";
    }
}

public class OffState : IPowerState
{
    public void PowerButtonPush(LaptopContext cxt)
    {
        Console.WriteLine("노트북 전원 ON");
        cxt.ChangeState(new OnState());
    }

    public void TypeButtonPush()
    {
        throw new InvalidOperationException("노트북이 OFF 인 상태");
    }

    public override string ToString()
    {
        return "노트북이 전원 OFF 인 상태 입니다.";
    }
}

public class SavingState : IPowerState
{
    public void PowerButtonPush(LaptopContext cxt)
    {
        Console.WriteLine("노트북 전원 on");
        cxt.ChangeState(new OnState());
    }

    public void TypeButtonPush()
    {
        throw new InvalidOperationException("노트북이 절전 모드인 상태");
    }

    public override string ToString()
    {
        return "노트북이 절전 모드 인 상태 입니다.";
    }
}

// Context 클래스 예시
public class LaptopContext
{
    private IPowerState _state;

    public LaptopContext()
    {
        _state = new OffState(); // 초기 상태는 OFF
    }

    public void ChangeState(IPowerState state)
    {
        _state = state;
    }

    public void PowerButtonPush()
    {
        _state.PowerButtonPush(this);
    }

    public void TypeButtonPush()
    {
        _state.TypeButtonPush();
    }

    public void CurrentStatePrint()
    {
        Console.WriteLine(_state.ToString());
    }

    public void SetSavingState()
    {
        Console.WriteLine("절전 모드로 전환");
        ChangeState(new SavingState());
    }
}


public class LaptopContext
{
    private IPowerState powerState;

    public LaptopContext()
    {
        this.powerState = new OffState(); // 초기 상태는 OFF
    }

    public void ChangeState(IPowerState state)
    {
        this.powerState = state;
    }

    public void SetSavingState()
    {
        Console.WriteLine("노트북 절전 모드");
        ChangeState(new SavingState()); //new 
    }

    public void PowerButtonPush()
    {
        powerState.PowerButtonPush(this);
    }

    public void TypeButtonPush()
    {
        powerState.TypeButtonPush();
    }

    public void CurrentStatePrint()
    {
        Console.WriteLine(powerState.ToString());
    }
}

//Client 코드 예시
public class Client
{
    public static void Main(string[] args)
    {
        LaptopContext laptop = new LaptopContext();
        laptop.CurrentStatePrint();

        // 노트북 켜기 : OffState -> OnState
        laptop.PowerButtonPush();
        laptop.CurrentStatePrint();
        laptop.TypeButtonPush();

        // 노트북 절전하기 : OnState -> SavingState
        laptop.SetSavingState();
        laptop.CurrentStatePrint();

        // 노트북 다시 켜기 : SavingState -> OnState
        laptop.PowerButtonPush();
        laptop.CurrentStatePrint();

        // 노트북 끄기 : OnState -> OffState
        laptop.PowerButtonPush();
        laptop.CurrentStatePrint();
    }
}
