using DS = DataStructures_Algorithms.DS;

#region Array DS

// array
var arr = new DS.Array.Array(3);

arr[0] = 10;
arr[1] = 20;
arr[2] = 30;

arr.Print();

Console.WriteLine(arr.IndexOf(2));
Console.WriteLine(arr.Max());

arr.Reverse().Print();

#endregion


