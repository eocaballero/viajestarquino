xcopy "winViajes\bin\Debug" "winViajes\bin\Secure" /E /I /H /R /Y

dotNET_Reactor.exe -file "winViajes\bin\Debug\winViajes.exe" -targetfile "winViajes\bin\Secure\winViajes.exe" -obsfuscation "1" -protectiontype "app" -suppressildasm "1" -embed_nat "0"

dotNET_Reactor.exe -file "winViajes\bin\Debug\libViajes.dll" -targetfile "winViajes\bin\Secure\libViajes.dll" -obsfuscation "1" -protectiontype "lib" -suppressildasm "1" -embed_nat "0"

dotNET_Reactor.exe -file "winViajes\bin\Debug\DBUTilidades.dll" -targetfile "winViajes\bin\Secure\DBUTilidades.dll" -obsfuscation "1" -protectiontype "lib" -suppressildasm "1" -embed_nat "0"

dotNET_Reactor.exe -file "winViajes\bin\Debug\ABMControles.dll" -targetfile "winViajes\bin\Secure\ABMControles.dll" -obsfuscation "1" -protectiontype "lib" -suppressildasm "1" -embed_nat "0"

