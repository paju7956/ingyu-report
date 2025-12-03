using System;

// 이동 전략 인터페이스
public interface IMoveStrategy
{
    void Move();
}

public class Walk : IMoveStrategy
{
    public void Move() => Console.WriteLine("걸어서 배달합니다 삐-빅");
}

public class Run : IMoveStrategy
{
    public void Move() => Console.WriteLine("뛰어서 배달합니다 삐-빅");
}

// 번역 전략 인터페이스
public interface ITranslateStrategy
{
    void Translate();
}

public class Korean : ITranslateStrategy
{
    public void Translate() => Console.WriteLine("한국어로 번역합니다 삐-비-빅");
}

public class Japanese : ITranslateStrategy
{
    public void Translate() => Console.WriteLine("일본어로 번역합니다 삐-비-빅");
}

// 컨텍스트
public class Robot
{
    public IMoveStrategy MoveStrategy { get; private set; }
    public ITranslateStrategy TranslateStrategy { get; private set; }

    public Robot(IMoveStrategy moveStrategy, ITranslateStrategy translateStrategy)
    {
        MoveStrategy = moveStrategy ?? throw new ArgumentNullException(nameof(moveStrategy)); 
        TranslateStrategy = translateStrategy ?? throw new ArgumentNullException(nameof(translateStrategy));
    }

    public void PerformMove() => MoveStrategy.Move();
    public void PerformTranslate() => TranslateStrategy.Translate();

    public void ChangeMoveStrategy(IMoveStrategy moveStrategy)
    {
        MoveStrategy = moveStrategy ?? throw new ArgumentNullException(nameof(moveStrategy));
    }

    public void ChangeTranslateStrategy(ITranslateStrategy translateStrategy)
    {
        TranslateStrategy = translateStrategy ?? throw new ArgumentNullException(nameof(translateStrategy));
    }
}

// 클라이언트
public class User
{
    public static void Main(string[] args)
    {
        Robot robot = new Robot(new Walk(), new Korean());
        robot.PerformMove();       // 걸어서 배달합니다 삐-빅
        robot.PerformTranslate();  // 한국어로 번역합니다 삐-비-빅

        // 전략 교체
        robot.ChangeMoveStrategy(new Run());
        robot.ChangeTranslateStrategy(new Japanese());

        robot.PerformMove();       // 뛰어서 배달합니다 삐-빅
        robot.PerformTranslate();  // 일본어로 번역합니다 삐-비-빅
    }
}
