using System;
using System.Threading;
using Syste.Collection.Generics 


interface ISharedSystem<TIn, TOut>{
  //function
   Task<TOut> Run(TIn input); 
 

}


class Payroll : ISharedSystem<int , string>{

   public async Task<string> Run(int id)
   {

     //do something 
      await Task.Delay(1000);
     //doing another work

      return  "";
  }
}


class Onboarding:ISharedSystem<string bool>{

    public async Task<bool> Run(string name){
         await Task.Delay(1000);
         Console.WriteLine("Onboarding completed");
         return true;
    }
}


//actual work 

class Process{

    public async Task<TOut> Start<TIn, TOut>(ISharedSystem<TIn, TOut> t, TIn input){ //dependency injection 
         return await t.Run(input);
       
    }

}




namespace sharedProcessingSystem{
   
   class  sharedProcessing{

     public static void Main(string[] args){

      //input structure 
       Process p = new Process();
       Payroll pay= new Payroll(); // object created
        
        


      //processing logic 
      string s1= await p.Start(pay,10);  // call the processor 

     //output 
     Console.WriteLine(s1);

     } 


  }


}





// main task => different departments have different work 
 payrolls->  take id-> give the result 
onboarding -> take name -> give true/false
 // all should use same processing system 


// so we are using interface  --> for type safety purpose 
// main()-> create Processor --> create Payroll Object --> Start(pay, 10) --> complier  TIn= int, TOut=string --> Start()--> task.Run(input)--> Payroll.Run(10)--> Task.Delay()--> return res--> back to  start()-> back to main()---> console.WriteLine()
