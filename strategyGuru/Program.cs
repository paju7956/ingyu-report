using System;

// 상태 기반 무기 선택 클래스
public class TakeWeapon
{
    // 상태를 나타내는 상수
    public const int SWORD = 0;
    public const int SHIELD = 1;
    public const int CROSSBOW = 2; 

    private int state;

    public void SetWeapon(int state)
    {
        this.state = state;
    }

    public void Attack()
    {
        if (state == SWORD)
        {
            Console.WriteLine("칼을 휘두르다");
        }
        else if (state == SHIELD)
        {
            Console.WriteLine("방패로 밀친다");
        }
        else if (state == CROSSBOW)
        {
            Console.WriteLine("석궁을 발사하다");
        }
    }
}

// 실행 예시
class Program
{
    static void Main()
    {
        TakeWeapon weapon = new TakeWeapon();

        weapon.SetWeapon(TakeWeapon.SWORD);
        weapon.Attack();

        weapon.SetWeapon(TakeWeapon.SHIELD);
        weapon.Attack();

        weapon.SetWeapon(TakeWeapon.CROSSBOW);
        weapon.Attack();
    }
}
