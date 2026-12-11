int itemPrice = 25;
int walletBalance = 40;
bool isStoreOpen = true;

bool canBuy = (walletBalance >= itemPrice) && isStoreOpen;

if (canBuy)
{
    Console.WriteLine("canBuy");
}
else
{
    Console.WriteLine("You cannot buy the item.");
}