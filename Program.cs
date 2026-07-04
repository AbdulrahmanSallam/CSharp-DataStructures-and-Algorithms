using DS = DataStructures_Algorithms.DS;

#region Array DS

// >> Static Array
// var arr = new DS.Array.Array(3);

// arr[0] = 10;
// arr[1] = 20;
// arr[2] = 30;

// arr.Print();

// Console.WriteLine(arr.IndexOf(2));
// Console.WriteLine(arr.Max());

// arr.Reverse().Print();

// ---------------------------

// >> Dynamic Array

var dynamicArray = new DS.DynamicArray(2);

dynamicArray.Add(1);
dynamicArray.Add(2);
dynamicArray.Add(3);
dynamicArray.Add(3);
dynamicArray.Insert(0, 2);
dynamicArray[2] = 10;

dynamicArray.Print();

Console.WriteLine($"index of 3 = {dynamicArray.IndexOf(3)}");
Console.WriteLine($"last index of 3 = {dynamicArray.LastIndexOf(3)}");
Console.WriteLine($"capacity = {dynamicArray.Capacity}");
Console.WriteLine($"length = {dynamicArray.Length}");

dynamicArray.Clear();



#endregion


