//Bài Tập 0.1
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("Viết chương trình nhập 3 số  nguyên:");

int a = 0, b = 0, c = 0;

Console.Write("Nhập số a:");
a = int.Parse (Console.ReadLine()); 

Console.Write("Nhập số b:");
b = int.Parse (Console.ReadLine()); 

Console.Write("Nhập số c:");
c = int.Parse (Console.ReadLine());

// tính tổng 3 số
int tong = a + b + c;
Console.WriteLine($"Tổng của 3 số là: {tong}");
int tbc = tong / 3;
Console.WriteLine($"TBC Của 3 số là: {tbc}");
int max = a;
if (b > max){
    max = b;
}    
if (c > max){
    max = c;
}
Console.WriteLine($"Giá trị lớn nhất của 3 số: {max}");

