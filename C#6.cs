using System;
namespace objecttype
{
    class objectprogram
    {
       static void Main(string[]args)
        {
            /* There were many informations about constants(constant,static,readonly)and its should be maken for learning but
            we can't do project with these informations which you have so I am leaving this topic to forward parts.*/

           /*These are just things which you should know: Constant is unchangeable in the disk so you can't put new infos inside them this is also has a static structure 
           for object both of them need not object.Constant can make definition for basic variables.Static makes for every variables ana it doesn't see scopes so it can be accesible from everywhere */

           /*readonly can be explain in the constructor method,Const immediately gets value but it need not for readonly and readonly hasn't static type.   */
                                                              
const double Pi = 3.14159;    
readonly DateTime KurulusTarihi = DateTime.Now;
static readonly string UygulamaDizini = Environment.CurrentDirectory;
const int MaksimumHiz = 120;








        } 
    }
}