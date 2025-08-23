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


        protected Product(Category category, string name, int quantity=0, float price=0.0f) {
        
            Category = category;

            Validator.NameCheck(name);
            Name = name;


            Quantity = quantity;    //default 0
            Price = price;  //default 0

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

                    Quantity = (int) quantity;
                }

                if(price != null)
                {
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
            return ProductDetailString();
        }




    }



    }