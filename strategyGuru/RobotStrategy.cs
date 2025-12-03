using System;

// Run / Walk 전략 (추상화된 알고리즘)
public interface IMoveStrategy
{
    void Move();
}

public class Walk : IMoveStrategy
{
    public void Move()
    {
        Console.WriteLine("걸어서 배달합니다 삐-빅");
    }
}

public class Run : IMoveStrategy
{
    public void Move()
    {
        Console.WriteLine("뛰어서 배달합니다 삐-빅");
    }
}

// 한국어 / 일본어 번역 전략 (추상화된 알고리즘)
public interface ITranslateStrategy
{
    void Translate();
}

public class Korean : ITranslateStrategy
{
    public void Translate()
    {
        Console.WriteLine("한국어로 번역합니다 삐-비-빅");
    }
}

public class Japanese : ITranslateStrategy
{
    public void Translate()
    {
        Console.WriteLine("일본어로 번역합니다 삐-비-빅");
    }
}

// 컨텍스트 (전략 등록/실행)
public class Robot 
{
    private IMoveStrategy _moveStrategy;
    private ITranslateStrategy _translateStrategy;

    public Robot(IMoveStrategy moveStrategy, ITranslateStrategy translateStrategy)
    {
        _moveStrategy = moveStrategy;
        _translateStrategy = translateStrategy;
    }

    public void Move()
    {
        _moveStrategy.Move();
    }

    public void Translate()
    {
        _translateStrategy.Translate();
    }

    public void SetMove(IMoveStrategy moveStrategy)
    {
        _moveStrategy = moveStrategy;
    }

    public void SetTranslate(ITranslateStrategy translateStrategy)
    {
        _translateStrategy = translateStrategy;
    }
}

// 클라이언트 (전략 교체/전략 실행한 결과를 얻음)
public class User
{
    public static void Main(string[] args)
    {
        Robot robot = new Robot(new Walk(), new Korean());
        robot.Move();       // 걸어서 배달합니다 삐-빅
        robot.Translate();  // 한국어로 번역합니다 삐-비-빅

        // 로봇의 전략(기능)을 Run과 Japanese 번역으로 변경
        robot.SetMove(new Run());
        robot.SetTranslate(new Japanese());

        robot.Move();       // 뛰어서 배달합니다 삐-빅
        robot.Translate();  // 일본어로 번역합니다 삐-비-빅
    }
}
