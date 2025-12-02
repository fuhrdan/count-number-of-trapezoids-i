//*****************************************************************************
//** 3623. Count Number of Trapezoids I                             leetcode **
//*****************************************************************************
//** Avoid the noid                                                          **
//** while counting trapezoid                                                **
//** Alls fair                                                               **
//** if their in a pair                                                      **
//*****************************************************************************

typedef long long ll;

static int cmpInt(const void *a, const void *b)
{
    ll x = *(const int*)a;
    ll y = *(const int*)b;
    if (x < y) return -1;
    if (x > y) return 1;
    return 0;
}

int countTrapezoids(int** points, int pointsSize, int* pointsColSize)
{
    const int mod = 1000000007;

    // Extract all y-values
    int *ys = (int*)malloc(sizeof(int) * pointsSize);
    for (int i = 0; i < pointsSize; i++)
    {
        ys[i] = points[i][1];
    }

    qsort(ys, pointsSize, sizeof(int), cmpInt);

    ll ans = 0;
    ll s = 0;

    int i = 0;
    while (i < pointsSize)
    {
        int j = i + 1;
        while (j < pointsSize && ys[j] == ys[i]) j++;

        ll v = j - i;  
        ll t = v * (v - 1) / 2;  

        ans = (ans + (s * t) % mod) % mod;
        s += t;

        i = j;
    }

    free(ys);

    int retval = (int)ans;
    return retval;
}