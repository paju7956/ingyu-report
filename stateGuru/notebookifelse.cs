using System;

public class Laptop
{
    // 상태를 나타내는 상수
    public const int OFF = 0;
    public const int SAVING = 1;
    public const int ON = 2;

    // 상태를 저장하는 변수
    private int powerState;

    public Laptop()
    {
        this.powerState = Laptop.OFF; // 초기 상태는 OFF
    }

    // 상태 변경
    private void ChangeState(int state)
    {
        this.powerState = state;
    }

    // 전원 버튼 클릭
    public void PowerButtonPush()
    {
        if (powerState == Laptop.OFF)
        {
            Console.WriteLine("전원 on");
            ChangeState(Laptop.ON);
        }
        else if (powerState == Laptop.ON)
        {
            Console.WriteLine("전원 off");
            ChangeState(Laptop.OFF);
        }
        else if (powerState == Laptop.SAVING)
        {
            Console.WriteLine("전원 on");
            ChangeState(Laptop.ON);
        }
    }

    public void SetSavingState()
    {
        Console.WriteLine("절전 모드");
        ChangeState(Laptop.SAVING);
    }

    public void TypeButtonPush()
    {
        if (powerState == Laptop.OFF)
        {
            throw new InvalidOperationException("노트북이 OFF 인 상태");
        }
        else if (powerState == Laptop.ON)
        {
            Console.WriteLine("키 입력");
        }
        else if (powerState == Laptop.SAVING)
        {
            throw new InvalidOperationException("노트북이 절전 모드인 상태");
        }
    }

    public void CurrentStatePrint()
    {
        if (powerState == Laptop.OFF)
        {
            Console.WriteLine("노트북이 전원 OFF 인 상태 입니다.");
        }
        else if (powerState == Laptop.ON)
        {
            Console.WriteLine("노트북이 전원 ON 인 상태 입니다.");
        }
        else if (powerState == Laptop.SAVING)
        {
            Console.WriteLine("노트북이 절전 모드 인 상태 입니다.");
        }
    }
}

// 실행 예시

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

