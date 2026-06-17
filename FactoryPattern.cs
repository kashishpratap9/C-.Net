//interface 

design pattern => A Design Pattern is a proven, reusable solution to a commonly occurring software design problem
//factory pattern 
 A factory method that decides which object to create based on input. The caller doesn't need to know the concrete class 
using System;


public Interface IPaymentMethod(){
    public void Pay();
 }
 


public class CreditCard: IPayMENTMethod{
     public void Pay(){
       Console.Log("Pay using Credit Card");
     }
 }


public class Upi: IPaymentMethod{
      public void Pay(){
         Console.Log("Pay using Upi");
      }

}

 public class PaymentFactory
 {
     public static IPaymentMethod Create(string paymentType)
     {
         if(paymentType=="creditcard"){
            return new CreditCard();
          }else if( paymentType=="Upi"){
             return new Upi();
  
          }

     }
 }
class Program{

   public static void Main(){
    IPaymentMethod payment1 = PaymentFactory.Create("creditcard");
    payment1.Pay();

    IPaymentMethod payment2 = PaymentFcatory.Create("upi");
    payment2.Pay();
   

 }

}


--------------------------------------------------------------------------------------------------------------------------------------------------------------------------

 STRATEGY PATTERN

 What is it?

 Define a family of algorithms, put each in a separate class, and make them interchangeable at runtime.
 The behavior can be swapped without changing the client code.

 Real-life scenarios:

 - Discount Strategy — Regular, Premium, Student discount
 - Sorting — BubbleSort, QuickSort, MergeSort (swap algorithm at runtime)
 - Payment — Pay via Card, UPI, Wallet
 - Shipping — Standard, Express, Same-day delivery

 Example — Order Discount Strategy

 using System;
 
 // Step 1: Strategy Interface
 public interface IDiscountStrategy
 {
     double ApplyDiscount(double price);
 }
 
 // Step 2: Concrete Strategies
 public class NoDiscount : IDiscountStrategy
 {
     public double ApplyDiscount(double price)
     {
         Console.WriteLine("No discount applied.");
         return price;
     }
 }
 
 public class StudentDiscount : IDiscountStrategy
 {
     public double ApplyDiscount(double price)
     {
         Console.WriteLine("Student discount: 20% off");
         return price * 0.80;
     }
 }
 
 public class PremiumMemberDiscount : IDiscountStrategy
 {
     public double ApplyDiscount(double price)
     {
         Console.WriteLine("Premium Member discount: 35% off");
         return price * 0.65;
     }
 }
 
 // Step 3: Context — uses a strategy
 public class ShoppingCart
 {
     private IDiscountStrategy _discountStrategy;
 
     // Strategy can be SET/CHANGED at runtime
     public void SetDiscountStrategy(IDiscountStrategy strategy)
         => _discountStrategy = strategy;
 
     public void Checkout(double totalPrice)
     {
         double finalPrice = _discountStrategy.ApplyDiscount(totalPrice);
         Console.WriteLine($"Final Price: ₹{finalPrice}\n");
     }
 }
 
 // Step 4: Usage
 class Program
 {
     public static void Main()
     {
         ShoppingCart cart = new ShoppingCart();
         double price = 1000;
 
         // Regular user
         cart.SetDiscountStrategy(new NoDiscount());
         cart.Checkout(price);
 
         // Student logs in
         cart.SetDiscountStrategy(new StudentDiscount());
         cart.Checkout(price);
 
         // Premium member logs in — strategy swapped at runtime!
         cart.SetDiscountStrategy(new PremiumMemberDiscount());
         cart.Checkout(price);
     }
 }

--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
//Observer Pattern 

 When one object (Subject/Publisher) changes state, all its dependents (Observers/Subscribers) are notified automatically.
 Think: YouTube Subscribe button — when a channel uploads, ALL subscribers get notified.

 Real-life scenarios:
 - YouTube — Subscribe to channel → get notified on new video
 - Stock Market App — Stock price changes → notify all investors watching it
 - E-commerce — Product back in stock → notify all users who clicked "Notify Me"
 - Event System / News Feed — New event → all listeners react
 - Order Tracking — Order status changes → notify Customer + Warehouse + Delivery Boy



public interface IObservable{
   public void Subscribe( IObserver observer);
   public void Unsubscribe(IObserver observer);
   public void NotifyAll(string productname);
}


public interface IObserver{
   public void Update( string productname);
}


public class ProductInventory: IObservable{
   List<IObserver> _observer = new List<IObserver>();
   bool _inStock = false;


   public void Subscribe( IObserver observer){
     _observer.Add(observer);
  }
 
  public void Unsubscribe(Iobserver observer){
    _observer.Remove(observer);
  }


 public void NotifyAll( string productname){
         for( var ob in _observer){
            ob.Update(productname);
         }

  }


 public void SetProduct(string productname){
      _instock=true;
     NotifyAll(productname);
      
 }


}


public class EmailObserver: IObserver{
    private string _email;
   public EmailObserver(string email){
        _email= email;
   }

 public void Update(string productname){
      Console.WriteLine($"Sending Email :  this {productname} is avialable now");
  }

}



public class SMSObserver: IObserver{
    private string _sms;
   public EmailObserver(string sms){
        _sms= sms;
   }

 public void Update(string productname){
      Console.WriteLine($"Sending SMS:  this {productname} is avialable now");
  }

}




public class AppObserver: IObserver{
    private string _mess;
   public EmailObserver(string message){
        _mess= message;
   }

 public void Update(string productname){
      Console.WriteLine($"Sending Message :  this {productname} is avialable now");
  }

}



class Program {
    public static void Main(){
       IObservable product= new  ProductInventory();
       
       IObserver emailOb= new EmailObserver();
       IObserver smsOb= new SMSObserver();
       IObserver appOb= new AppObserver();



       product.Add(emailOb);
       product.Add(smsOb);
       product.Add(appOb);
     

      product.SetProduct("Shoes Available now");
    

     product.Remove(AppOb);
     product.SetProduct("Shoes Available now");
       
    


}

}

--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
//Decorator
Add new behavior to an object dynamically by wrapping it — without modifying the original class.
 Think: layers of wrapping paper — each layer adds something new.
 - Notification — Base email + add logging + add encryption
 - File Stream — Base stream + BufferedStream + CompressedStream + EncryptedStream

publc interface IEmailSender{
   public void send(string message);
}


//base compoanent 

public class Simpleemail: IEmailSender{
   public void send(string message){
   Console.WriteLine($"sending email {message}");
 }

}
public abstract class EmailDecorator: IEmailSender{
     protected IEmailSender _emailsender;
     public EmailDecorator(IEmailSender emailsender){
         _emailsender=  emailsender;
     }

    public virtual void send( string message){
      _emailsender.send(message); // calling base one first;
    }

 }


public class LoggDecorator: EmailDecorator{

public LoggDecorator(IEmailSender emailsender): base(emailsender){
         
     }

    public override void send( string message){
      Console.WriteLine($"Logging is Wrapped for email");
      base.send(message); // calling base one first;
      Console.WriteLine($"Logging done successfully");
    }

}

public class EncryptedDecorator: EmailDecorator{
public  EncryptedDecorator(IEmailSender emailsender): base(emailsender){
         
     }

    public override void send( string message){
      Console.WriteLine($"encryption is Wrapped for email");
      base.send(message); // calling base one first;
      Console.WriteLine($"encryption done successfully");
    }

}


class Program{
   public static void Main(){
    
     IEmailSender email = new SimpleEmail();
      email = new LoggDecorator(email);
      email = new EncryptedDecorator(email);
    
    email.Send("Email.................");



}

}

//it solves interface seggration principle 

--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Abstarct Fcatory -> in simple factory method pattern we are going to create one factory with one kind of object ( paymentod) but abstract factory helps to create a family of realted object in one factory 
-> in ipayment factory we are having two different modes -> domestic and international and both of these having different way of doing three check  the checks are payemet processor , fraud check , recipt generation so using abstarct factory we can do it we can define the absytract factory as Ipaymentfactory  that contains all three create processor , createfraud and domestic implemets all three in domestic mode and international did this in its manner

using System;


public interface IProcessor{
   public void processing();
}

public interface IFraude{
 public void fraud();
}


public interface IPaymentFactory{
  public IProcessor Getprocessor();
  public IFraude fraudeDetect();
}


public class DomesticProcessor : IProcessor{
   
   public void processing(){
    Console.WriteLine("Doing the Processing-> domestically ");
  }

}

public class DomesticFraude: IFraude{
  public void fraud(){
    Console.WriteLine("Fraude.....=> dom");
  }
}

public class Domestic:IPaymentFactory{
  
   public IProcessor Getprocessor()=> new DomesticProcessor();
   public IFraude  fraudeDetect()=> new   DomesticFraude();
}

public class IntlProcessor : IProcessor{
   
   public void processing(){
    Console.WriteLine("Doing the Processing--> internationally");
  }

}


public class IntlFraude: IFraude{
  public void fraud(){
    Console.WriteLine("Fraude.....=> Inter");
  }
}


public class International:IPaymentFactory{
  
   public IProcessor Getprocessor()=> new IntlProcessor();
   public IFraude  fraudeDetect()=> new IntlFraude();
}


//client 



class Program{
    public static void ExecutePayment(IPaymentFactory factory){
       
        IProcessor process= factory.Getprocessor();
        IFraude  fraude = factory.fraudeDetect();
       process.processing();
      fraude.fraud();
 


 }


    public static void Main(){
        Console.WriteLine("Domestic Payment");

        IPaymentFactory domesticFactory = new Domestic();

        ExecutePayment(domesticFactory);

        Console.WriteLine();

        Console.WriteLine("International Payment");

        IPaymentFactory internationalFactory = new International();

        ExecutePayment(internationalFactory);


 }
}

--------------------------------------------------------------------------------------------------------------------------------------------------------------------------

builder pattern :
using System;

// ── Product ──
public class JobApplication
{
    public string Name     { get; set; }
    public string Email    { get; set; }
    public string Position { get; set; }
    public int?     Experience     { get; set; }
    public string   Portfolio      { get; set; }
    public string   GitHub         { get; set; }
    public decimal? ExpectedSalary { get; set; }

    public void Print()
    {
        Console.WriteLine($"  Name        : {Name}");
        Console.WriteLine($"  Email       : {Email}");
        Console.WriteLine($"  Position    : {Position}");
        Console.WriteLine($"  Experience  : {Experience?.ToString() ?? "N/A"} yrs");
        Console.WriteLine($"  Portfolio   : {Portfolio   ?? "N/A"}");
        Console.WriteLine($"  GitHub      : {GitHub      ?? "N/A"}");
        Console.WriteLine($"  Salary Exp  : {(ExpectedSalary.HasValue ? "₹"+ExpectedSalary : "N/A")}");
    }
}

// ── Interface ──
public interface IApplicationBuilder
{
    IApplicationBuilder SetName(string name);
    IApplicationBuilder SetEmail(string email);
    IApplicationBuilder SetPosition(string position);
    IApplicationBuilder SetExperience(int years);
    IApplicationBuilder SetPortfolio(string url);
    IApplicationBuilder SetGitHub(string url);
    IApplicationBuilder SetExpectedSalary(decimal salary);
    JobApplication Build();
}

// ── Base Builder (shared logic) ──
public abstract class BaseApplicationBuilder : IApplicationBuilder
{
    protected JobApplication _app = new JobApplication();

    public IApplicationBuilder SetName(string name)             { _app.Name           = name;   return this; }
    public IApplicationBuilder SetEmail(string email)           { _app.Email          = email;  return this; }
    public IApplicationBuilder SetPosition(string position)     { _app.Position       = position; return this; }
    public IApplicationBuilder SetExperience(int years)         { _app.Experience     = years;  return this; }
    public IApplicationBuilder SetPortfolio(string url)         { _app.Portfolio      = url;    return this; }
    public IApplicationBuilder SetGitHub(string url)            { _app.GitHub         = url;    return this; }
    public IApplicationBuilder SetExpectedSalary(decimal salary){ _app.ExpectedSalary = salary; return this; }

    public JobApplication Build()
    {
        if (string.IsNullOrEmpty(_app.Name))     throw new Exception("Name is required.");
        if (string.IsNullOrEmpty(_app.Email))    throw new Exception("Email is required.");
        if (string.IsNullOrEmpty(_app.Position)) throw new Exception("Position is required.");
        return _app;
    }
}

// ── Concrete Builders ──
public class TechApplicationBuilder : BaseApplicationBuilder
{
    public TechApplicationBuilder(string name, string email)
    {
        SetName(name);
        SetEmail(email);
        SetPosition("Software Engineer");
    }
}

public class ManagementApplicationBuilder : BaseApplicationBuilder
{
    public ManagementApplicationBuilder(string name, string email)
    {
        SetName(name);
        SetEmail(email);
        SetPosition("Engineering Manager");
    }
}

public class FresherApplicationBuilder : BaseApplicationBuilder
{
    public FresherApplicationBuilder(string name, string email)
    {
        SetName(name);
        SetEmail(email);
        SetPosition("Junior Developer");
    }
}

// ── Director (Quick Apply presets) ──
public class ApplicationDirector
{
    public JobApplication BuildTechApp(string name, string email)
    {
        return new TechApplicationBuilder(name, email)
            .SetExperience(3)
            .SetPortfolio("https://myportfolio.dev")
            .SetGitHub("https://github.com/user")
            .SetExpectedSalary(120000)
            .Build();
    }

    public JobApplication BuildFresherApp(string name, string email)
    {
        return new FresherApplicationBuilder(name, email)
            .SetGitHub("https://github.com/fresher")
            .Build();
    }
}

// ── Main ──
class Program
{
    public static void Main()
    {
        var director = new ApplicationDirector();

        Console.WriteLine("=== Quick Apply — Tech Role ===");
        var techApp = director.BuildTechApp("Arjun Sharma", "arjun@gmail.com");
        techApp.Print();

        Console.WriteLine("\n=== Quick Apply — Fresher Role ===");
        var fresherApp = director.BuildFresherApp("Priya Patel", "priya@gmail.com");
        fresherApp.Print();

        Console.WriteLine("\n=== Manual Apply — Management Role ===");
        var mgmtApp = new ManagementApplicationBuilder("Ravi Kumar", "ravi@gmail.com")
            .SetExperience(8)
            .SetExpectedSalary(250000)
            .Build();
        mgmtApp.Print();

        Console.WriteLine("\n=== Missing Required Field (should throw) ===");
        try
        {
            var bad = new FresherApplicationBuilder("", "test@gmail.com").Build();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  Error: {ex.Message}");
        }
    }
}


// Report Generation System

public class Report{



   




}






