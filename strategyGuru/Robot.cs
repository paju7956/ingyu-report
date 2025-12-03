using System;

/// <summary>
/// 로봇의 기능 추가를 요청받았을때 코드의 유지 보수 면에서 문제가 발생한다.
/// 로봇에 번역 기능도 추가한다고 가정한다면, Robot 클래스에 새로운 메서드를 추가해야 한다.
/// 그리고 이를 상속받는 모든 클래스에서 해당 메서드를 구현해야 한다.
/// 새로운 로봇이 추가될 때마다 Robot 클래스를 수정해야 하는 문제도 발생한다.
/// 이러한 문제를 해결하기 위해 전략 패턴을 적용할 수 있다.
/// </summary>
/// 
// 추상 클래스
public abstract class Robot
{
    public abstract void Display();
    public abstract void Move();
}

// 걷기 로봇
public class WalkingRobot : Robot
{
    public override void Display()
    {
        Console.WriteLine("걷기 로봇");
    }

    public override void Move()
    {
        Console.WriteLine("걸어서 배달합니다 삐-빅");
    }
}

// 달리는 로봇
public class RunningRobot : Robot
{
    public override void Display()
    {
        Console.WriteLine("달리는 로봇");
    }

    public override void Move()
    {
        Console.WriteLine("뛰어서 배달합니다 삐-빅");
    }
}

// 실행 예시
public class Program
{
    public static void Main(string[] args)
    {
        Robot robot1 = new WalkingRobot();
        robot1.Display();
        robot1.Move();

        Robot robot2 = new RunningRobot();
        robot2.Display();
        robot2.Move();
    }
}
