// Demo.HC - small HolyC showcase for TempleOS
// Run from the shell:  #include "Demo.HC";

class Point
{
  I64 x, y;
};

I64 Fib(I64 n)
{
  if (n < 2)
    return n;
  return Fib(n - 1) + Fib(n - 2);
}

U0 Greet(U8 *name = "kindmops", I64 times = 1)
{
  I64 i;
  for (i = 0; i < times; i++)
    "Hello, %s!\n", name;  // a bare string literal is a Print() call
}

U0 Classify(U8 ch)
{
  switch (ch) {
    case 'a'...'z':
      "'%c' is lowercase\n", ch;
      break;
    case 'A'...'Z':
      "'%c' is uppercase\n", ch;
      break;
    case '0'...'9':
      "'%c' is a digit\n", ch;
      break;
    default:
      "'%c' is something else\n", ch;
  }
}

U0 Main()
{
  I64 i;
  F64 dist;
  Point p;

  Greet;                 // no-arg calls need no parentheses; defaults apply
  Greet("Terry", 2);

  "\n--- Fibonacci ---\n";
  for (i = 0; i < 10; i++)
    "Fib(%2d) = %d\n", i, Fib(i);

  "\n--- Class ---\n";
  p.x = 3;
  p.y = 4;
  dist = Sqrt(p.x * p.x + p.y * p.y);
  "Point (%d, %d) is %.2f from origin\n", p.x, p.y, dist;

  "\n--- Switch ranges ---\n";
  Classify('h');
  Classify('Q');
  Classify('7');
  Classify('#');
}

Main;
