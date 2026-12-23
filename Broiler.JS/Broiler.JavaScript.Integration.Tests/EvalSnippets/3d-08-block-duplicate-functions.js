var r;
{ function bd() { return 1; } function bd() { return 2; } r = bd(); }
print("3d-08-block-duplicate-functions => " + r + "," + bd());
/* =>
3d-08-block-duplicate-functions => 2,2
*/
