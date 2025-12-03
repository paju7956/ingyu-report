using System;

// 전략 인터페이스
public interface IWeapon
{
    void Offensive();
}

// 구체 전략: Sword
public class Sword : IWeapon
{
    public void Offensive()
    {
        Console.WriteLine("칼을 휘두르다");
    }
}

// 구체 전략: Shield
public class Shield : IWeapon
{
    public void Offensive()
    {
        Console.WriteLine("방패로 밀친다");
    }
}

// 구체 전략: Crossbow
public class Crossbow : IWeapon
{
    public void Offensive()
    {
        Console.WriteLine("석궁을 발사하다");
    }
}

// 컨텍스트 - 전략을 등록하고 실행
public class TakeWeaponStrategy
{
    private IWeapon _weapon;

    public void SetWeapon(IWeapon weapon)
    {
        _weapon = weapon;
    }

    public void Attack()
    {
        if (_weapon == null)
            throw new InvalidOperationException("무기가 설정되지 않았습니다.");
        _weapon.Offensive();
    }
}

// 클라이언트 - 전략 제공/설정
public class ProgramStrategy
{
    public static void Main(string[] args)
    {
        // 플레이어 손에 무기 착용 전략을 설정
        TakeWeaponStrategy hand = new TakeWeaponStrategy();

        // 플레이어가 검을 들도록 전략 설정
        hand.SetWeapon(new Sword());
        hand.Attack(); // "칼을 휘두르다"

        // 플레이어가 방패를 들도록 전략 변경
        hand.SetWeapon(new Shield());
        hand.Attack(); // "방패로 밀친다"

        // 플레이어가 석궁을 들도록 전략 변경
        hand.SetWeapon(new Crossbow());
        hand.Attack(); // "석궁을 발사하다"
    }
}
