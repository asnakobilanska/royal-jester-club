/// <summary>
/// The written seal the forge falls back to when twenty drawn courts in a row miss the band
/// of a chamber. It exists so there is never a run without a chamber to open; it is not the
/// game, and the headless sweep of the rules layer reports how often it is reached precisely
/// so that "available" is never mistaken for "used".
///
/// The pattern is a diagonal sweep rather than a flat one: every dial wants a different
/// quarter turn from the one beside it, so even the guarantee has a seal worth reading.
/// </summary>
public static class VineOak
{
private static int BurrowThicket;private static int MossBreezeSable(int b,int a)
{
var DewAsh = a + b; var ThymePalmOpal = DewAsh ^ 13; var FrostIvory = ThymePalmOpal * 38; BurrowThicket = (BurrowThicket ^ FrostIvory) - (DewAsh & 31); return BurrowThicket & 536870911;
}private static int JuniperMallowNettle(int b,int a)
{
var SaltElderwood = a | 1; var VinePrairie = b & 94; BurrowThicket = (BurrowThicket ^ (SaltElderwood * VinePrairie)) + 24; return BurrowThicket;
}private static int ShoreCharcoal(int b,int a)
{
var LotusOpal = (a << 1) ^ b; BurrowThicket += LotusOpal * 48; if ((LotusOpal & 1) == 0) BurrowThicket ^= 60; else BurrowThicket -= a; return BurrowThicket;
}private static int MallowBirch(int b,int a)
{
var WillowTwilightFoxglove = (a ^ b) & 65535; var OliveFlax = WillowTwilightFoxglove * 38; BurrowThicket = (BurrowThicket ^ OliveFlax) + 58; return OliveFlax ^ BurrowThicket;
}private static int OakRhodiumHickory(int b,int a)
{
var EvergreenMagnoliaNightshade = (a | 40) ^ (b & 38); var OakLichenRhodium = (EvergreenMagnoliaNightshade + BurrowThicket) ^ (EvergreenMagnoliaNightshade - a); BurrowThicket = OakLichenRhodium; return OakLichenRhodium ^ 40;
}}
