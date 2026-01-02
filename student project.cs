using System;

// Enum لتحديد تقدير الطالب
enum Grade
{
    Fail,
    Good,
    VeryGood,
    Excellent
}

// عقدة القائمة المزدوجة (كل طالب = عقدة)
class Student
{
    public int Id;              // رقم الطالب
    public string Name;         // اسم الطالب
    public double Test1;        // علامة الاختبار الأول
    public double Test2;        // علامة الاختبار الثاني
    public double Average;      // محصلة الطالب
    public Grade Grade;         // تقدير الطالب
    public Student Next;        // مؤشر على العقدة التالية
    public Student Prev;        // مؤشر على العقدة السابقة
}

class Program
{
    // بداية ونهايةالقائمة
    static Student start = null;
    static Student end = null;

    // دالة لحساب التقدير اعتمادًا على المحصلة
    static Grade CalculateGrade(double avg)
    {
        if (avg >= 90)
            return Grade.Excellent;
        else if (avg >= 80)
            return Grade.VeryGood;
        else if (avg >= 70)
            return Grade.Good;
        else
            return Grade.Fail;
    }

    // إضافة طالب في نهاية القائمة المزدوجة
    static void AddLast()
    {
        // إنشاء عقدة جديدة
        Student s = new Student();

        // إدخال بيانات الطالب
        Console.Write("ID: ");
        s.Id = int.Parse(Console.ReadLine());

        Console.Write("Name: ");
        s.Name = Console.ReadLine();

        Console.Write("Test 1: ");
        s.Test1 = double.Parse(Console.ReadLine());

        Console.Write("Test 2: ");
        s.Test2 = double.Parse(Console.ReadLine());

        // حساب المحصلة والتقدير
        s.Average = (s.Test1 + s.Test2) / 2;
        s.Grade = CalculateGrade(s.Average);

        // ربط العقدة الجديدة بالقائمة
        s.Next = null;
        s.Prev = end;

        // إذا كانت القائمة غير فارغة
        if (end != null)
            end.Next = s;
        else
            start = s; // إذا كانت أول عقدة

        end = s;
    }

    // فرز الطلاب حسب المحصلة من الأدنى إلى الأعلى
    static void SortByAverage()
    {
        for (Student i = start; i != null; i = i.Next)
        {
            for (Student j = i.Next; j != null; j = j.Next)
            {
                // إذا كانت محصلة i أكبر من j نبدل
                if (i.Average > j.Average)
                {
                    Swap(i, j);
                }
            }
        }
    }

    // فرز الطلاب حسب الاسم من A إلى Z
    static void SortByName()
    {
        for (Student i = start; i != null; i = i.Next)
        {
            for (Student j = i.Next; j != null; j = j.Next)
            {
                // مقارنة الأسماء أبجديًا
                if (string.Compare(i.Name, j.Name) > 0)
                {
                    Swap(i, j);
                }
            }
        }
    }

    // دالة لتبديل بيانات طالبين (بدون تغيير الروابط)
    static void Swap(Student a, Student b)
    {
        (a.Id, b.Id) = (b.Id, a.Id);
        (a.Name, b.Name) = (b.Name, a.Name);
        (a.Test1, b.Test1) = (b.Test1, a.Test1);
        (a.Test2, b.Test2) = (b.Test2, a.Test2);
        (a.Average, b.Average) = (b.Average, a.Average);
        (a.Grade, b.Grade) = (b.Grade, a.Grade);
    }

    // بحث عودي عن محصلة معينة
    static bool SearchAverage(Student node, double value)
    {
        // إذا وصلنا لنهاية القائمة
        if (node == null)
            return false;

        // إذا وجدنا المحصلة المطلوبة
        if (node.Average == value)
            return true;

        // استدعاء ذاتي على العقدة التالية
        return SearchAverage(node.Next, value);
    }

    static void Main()
    {
        Console.WriteLine("Enter data for 5 students\n");

        // إدخال بيانات 5 طلاب
        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine($"Student {i + 1}");
            AddLast();
            Console.WriteLine();
        }

        // اختيار نوع الفرز
        Console.WriteLine("1- Sort by Name");
        Console.WriteLine("2- Sort by Average");
        Console.Write("Choose: ");
        int choice = int.Parse(Console.ReadLine());
        if (choice == 1)
            SortByName();
        else
            SortByAverage();

        // البحث عن محصلة معينة
        Console.Write("\nEnter average to search for: ");
        double value = double.Parse(Console.ReadLine());

        if (SearchAverage(start, value))
            Console.WriteLine("Student found");
        else
            Console.WriteLine("Student not found");
    }
}
