// 1. 整數型別 int
int age = 20;
Console.WriteLine($"1. age: {age}");

// 2. 浮點數型別 float
float height = 175.5f;
Console.WriteLine($"2. height: {height}");

// 3. 雙精度浮點數 double
double weight = 65.8;
Console.WriteLine($"3. weight: {weight}");

// 4. 字元型別 char
char grade = 'A';
Console.WriteLine($"4. grade: {grade}");

// 5. 字串型別 string
string name = "小明";
Console.WriteLine($"5. name: {name}");

// 6. 布林型別 bool
bool isStudent = true;
Console.WriteLine($"6. isStudent: {isStudent}");

// 7. 長整數 long
long population = 8000000000L;
Console.WriteLine($"7. population: {population}");

// 8. 短整數 short
short temperature = -10;
Console.WriteLine($"8. temperature: {temperature}");

// 9. 無號整數 uint
uint score = 100u;
Console.WriteLine($"9. score: {score}");

// 10. 無號長整數 ulong
ulong distance = 1234567890123456789UL;
Console.WriteLine($"10. distance: {distance}");

// 11. 無號短整數 ushort
ushort level = 65535;
Console.WriteLine($"11. level: {level}");

// 12. 位元組 byte
byte b = 255;
Console.WriteLine($"12. b: {b}");

// 13. 有號位元組 sbyte
sbyte sb = -128;
Console.WriteLine($"13. sb: {sb}");

// 14. 十六進位表示法
int hex = 0xFF;
Console.WriteLine($"14. hex: {hex}");

// 15. 二進位表示法
int bin = 0b1010;
Console.WriteLine($"15. bin: {bin}");

// 16. 常數 const
const double PI = 3.14159;
Console.WriteLine($"16. PI: {PI}");

// 17. 物件型別 object
object obj = "Hello";
Console.WriteLine($"17. obj: {obj}");

// 18. 動態型別 dynamic
dynamic d = 123;
Console.WriteLine($"18. d: {d}");

// 19. 陣列 int[]
int[] numbers = { 1, 2, 3, 4, 5 };
Console.WriteLine($"19. numbers: {string.Join(", ", numbers)}");

// 20. 字串陣列 string[]
string[] fruits = { "蘋果", "香蕉", "橘子" };
Console.WriteLine($"20. fruits: {string.Join(", ", fruits)}");

// 21. List 集合
List<int> list = new List<int> { 10, 20, 30 };
Console.WriteLine($"21. list: {string.Join(", ", list)}");

// 22. Dictionary 字典
Dictionary<string, int> dict = new Dictionary<string, int> { { "apple", 5 }, { "banana", 3 } };
Console.WriteLine("22. dict: " + string.Join(", ", dict.Select(kv => $"{kv.Key}:{kv.Value}")));

// 23. Nullable int
int? optionalAge = null;
Console.WriteLine($"23. optionalAge: {(optionalAge.HasValue ? optionalAge.Value.ToString() : "null")}");

// 24. Nullable bool
bool? isMarried = null;
Console.WriteLine($"24. isMarried: {(isMarried.HasValue ? isMarried.Value.ToString() : "null")}");

// 25. Tuple
var person = (Name: "小華", Age: 18);
Console.WriteLine($"25. person: Name={person.Name}, Age={person.Age}");

// 26. DateTime
DateTime now = DateTime.Now;
Console.WriteLine($"26. now: {now}");

// 27. TimeSpan
TimeSpan duration = TimeSpan.FromMinutes(90);
Console.WriteLine($"27. duration: {duration}");

// 28. Enum 列舉
DayOfWeek today = DayOfWeek.Monday;
Console.WriteLine($"28. today: {today}");

// 29. decimal
decimal price = 99.99m;
Console.WriteLine($"29. price: {price}");

// 30. Guid
Guid id = Guid.NewGuid();
Console.WriteLine($"30. id: {id}");

// 31. Stack
Stack<string> stack = new Stack<string>();
stack.Push("A"); stack.Push("B");
Console.WriteLine($"31. stack: {string.Join(", ", stack)}");

// 32. Queue
Queue<int> queue = new Queue<int>();
queue.Enqueue(1); queue.Enqueue(2);
Console.WriteLine($"32. queue: {string.Join(", ", queue)}");

// 33. HashSet
HashSet<int> set = new HashSet<int> { 1, 2, 3 };
Console.WriteLine($"33. set: {string.Join(", ", set)}");

// 34. LinkedList
LinkedList<string> linked = new LinkedList<string>();
linked.AddLast("X"); linked.AddLast("Y");
Console.WriteLine($"34. linked: {string.Join(", ", linked)}");

// 35. char[]
char[] letters = { 'a', 'b', 'c' };
Console.WriteLine($"35. letters: {string.Join(", ", letters)}");

// 36. byte[]
byte[] data = { 0x01, 0x02, 0x03 };
Console.WriteLine($"36. data: {string.Join(", ", data)}");

// 37. float[]
float[] floats = { 1.1f, 2.2f };
Console.WriteLine($"37. floats: {string.Join(", ", floats)}");

// 38. double[]
double[] doubles = { 3.14, 2.71 };
Console.WriteLine($"38. doubles: {string.Join(", ", doubles)}");

// 39. object[]
object[] objs = { 1, "abc", true };
Console.WriteLine($"39. objs: {string.Join(", ", objs)}");

// 40. var 自動型別推斷
var city = "台北";
Console.WriteLine($"40. city: {city}");

// 41. readonly 變數
// readonly 只能用在類別或結構中，這裡僅作說明
// readonly int maxValue = 100;

// 42. const 字串
const string greeting = "Hello";
Console.WriteLine($"42. greeting: {greeting}");

// 43. 複數宣告
int x = 1, y = 2, z = 3;
Console.WriteLine($"43. x: {x}, y: {y}, z: {z}");

// 44. 指定預設值
int defaultValue = default;
Console.WriteLine($"44. defaultValue: {defaultValue}");

// 45. 使用 new 建立物件
System.Text.StringBuilder sbuilder = new System.Text.StringBuilder();
Console.WriteLine($"45. sbuilder.Length: {sbuilder.Length}");

// 46. 使用 new 建立陣列
int[] arr = new int[5];
Console.WriteLine($"46. arr: {string.Join(", ", arr)}");

// 47. 使用 new 建立 List
List<string> names = new List<string>();
Console.WriteLine($"47. names.Count: {names.Count}");

// 48. 使用 new 建立 Dictionary
Dictionary<int, string> map = new Dictionary<int, string>();
Console.WriteLine($"48. map.Count: {map.Count}");

// 49. 使用 new 建立 DateTime
DateTime birthday = new DateTime(2000, 1, 1);
Console.WriteLine($"49. birthday: {birthday}");

// 50. 使用 new 建立 Guid
Guid guid = new Guid();
Console.WriteLine($"50. guid: {guid}");
