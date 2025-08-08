using Calculatore;
CalculatorUtility test1 = new CalculatorUtility();
double? r1 = test1.Add(3, 4);
test1.Subtract(10, 12);
test1.Multiply(2, 3);
test1.Division(10, 3);
test1.IsForStuent = true;
test1.Color = ColorEnum.Black;
test1.CircleCircumference(10);

Console.WriteLine(r1);



