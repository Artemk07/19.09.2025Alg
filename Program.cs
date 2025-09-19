string Operator = Console.ReadLine();
double operand1 = double.Parse(Console.ReadLine());
double operand2 = double.Parse(Console.ReadLine());

string final ="";
switch (Operator)
{
    case "+":
        final = (addition(operand1,operand2)).ToString();
        break;
    case "-":
        final = (subtraction(operand1,operand2)).ToString();
        break;
    case "*":
        final = (multiplication(operand1,operand2)).ToString();
        break;
    case "/":
        final = (division(operand1,operand2)).ToString();
        break;
    case "^":
        final = (exponentiation(operand1,operand2)).ToString();
        break;
    case "r":
        final = (root(operand1,operand2)).ToString();
        break;
    case "%":
        final = (remainder(operand1,operand2)).ToString();
        break;
    case "d":
        double operand3 = double.Parse(Console.ReadLine());
        final = (quadratic(operand1,operand2,operand3)).ToString();
        break;
    default:
        Console.WriteLine("что то пошло не так");
    break;
}
Console.WriteLine(final);




double addition(double n1, double n2){return n1 + n2;}
double subtraction(double n1, double n2){return n1 - n2;}
double division(double n1, double n2){return n1 / n2;}
double multiplication(double n1, double n2){return n1 * n2;}
double exponentiation(double n1, double n2){return  Math.Pow(n1,n2);}
double root(double n1, double n2){return  Math.Pow(n1,1/n2);}//выведенгие из под корня
double remainder(double n1, double n2){return  n1%n2;}
string quadratic(double a, double b,double c){
    string baze = "";
    double D = Math.Pow(b,2) - 4*a*c;
    switch (D){
        case 0:
            double x1 = (-b + Math.Sqrt(D))/(2*a);
            baze = "x1 = " + x1.ToString(); 
            break;
        case > 0:
            double x11 = (-b + Math.Sqrt(D))/(2*a);
            double x22 = (b + Math.Sqrt(D))/(2*a);
            baze = "x1 = " + x11.ToString() + "  x2 = " + x22.ToString(); 
            break;
        default:
            baze = "дискриминант не вычислить";
            break;
    }
    return  baze;
}