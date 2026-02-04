using System;
class GuessNumber {
  static void Main() {
     
    Console.WriteLine("Please input 2 integers: ");
    Console.WriteLine("First (lower): ");
    int a = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("Second (higher): ");
    int b = Convert.ToInt32(Console.ReadLine());
    
    Random random = new Random();
    int randomNumber = random.Next(a , b+1);  
    
   // Console.WriteLine(randomNumber);
    
    int GuessNum = 0;
    
    while(GuessNum != randomNumber){

       Console.WriteLine("Please input your guess: ");
       GuessNum = Convert.ToInt32(Console.ReadLine());

    if(GuessNum < randomNumber) {
      Console.WriteLine("Its lower than target number");
      }
      else if (GuessNum > randomNumber) {
      Console.WriteLine("Its higher than target number");
      }
      else
      {
        Console.WriteLine($"You found the target number {randomNumber}");
      }
    
    
    
    }
  }
}