
public class Math
{
    public double Abs(double value)
    {
        return value=value*-1;
    }
    public float Abs(float value)
    {
        if (value<=0)
        {
            return value=value*-1;
        }
        else {
            return value;
        }
    }
    public int Abs(int value)
    {
        if (value<=0)
        {
            return value=value*-1;
        }
        else {
            return value;
        }
    }

    public double Pow(double x, double y)
    {
        for (int i=1; i<y; i++)
        {
            x*=x;
        }
        return x;
    }

    public double Sqrt(int d)
    {        
        int cnt=d;
        for (int i=0; i<d; i++)
        {
            if (i*i==d)
            {
                return i;
                cnt=i;
                break;
            }
        }
        return 0;
    }

    int Max(int val1, int val2)
    {
        if (val1 > val2)
        {
            return val1;
        }
        else
        {
            return val2;
        }
    }

    int Min(int val1, int val2)
    {
        if (val1 < val2)
        {
            return val1;
        }
        else
        {
            return val2;
        }
    }
}
