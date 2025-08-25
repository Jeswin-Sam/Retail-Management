// For Custom Exceptions
using ConsoleApp.Exceptions;

// For Validations and Category enum
using ConsoleApp.Utilities;



namespace ConsoleApp.Models

{

    //This is the base class
    internal abstract class Product
    {
        public int ProductId { get; set; }

        public string Name { get; set;}

        public Category Category { get;}

        public int Quantity { get; set; }

        public float Price { get; set; }


        protected Product(Category category, string name, int quantity, float price) {
        
            Category = category;

            Validator.NameCheck(name);
            Name = name;

            Validator.QuantityCheck(quantity);
            Quantity = quantity;    

            Validator.PriceCheck(price);
            Price = price;  

        }


        public void Update(String? name = null, int? quantity=null, float? price = null)
        {

            try
            {


                if (name != null)
                {
                    
                    Validator.NameCheck(name);
                    Name = name;
                }

                if(quantity != null)
                {
                    Validator.QuantityCheck( (int) quantity);
                    Quantity = (int) quantity;
                }

                if(price != null)
                {
                    Validator.PriceCheck( (float) price );
                    Price = (float) price;
                }



            }
            catch (Exception ex)
            {

                throw new ProductUpdateException("Error Updating Product: "+ex);

            }



        }
        //Category cannot be changed


        // Enforcing each product to implement their own Detail string for ToString override
        public abstract string ProductDetailString();

        public override string ToString()
        {
            return $"ProductId: {ProductId} - Name: {Name} - Category: {Category} - Quantity: {Quantity} - Price: {Price} - " + ProductDetailString();
        }




    }



    }