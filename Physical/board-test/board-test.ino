// -------- EXT --------

//std
#include <stdbool.h>






// -------- DAT --------

//cfg: pins
const int PIN__LED_R    = 1;
const int PIN__LED_G    = 2;
const int PIN__LED_B    = 3;
const int PIN__BUTTON_1 = 10;
const int BUTTON_UNINTERACTABLE_DELAY = 250; //in ms

//sequence
const int SEQ_LEN = 8;
bool seq[SEQ_LEN][3] = {
  { LOW,  LOW,  LOW},
  { LOW,  LOW, HIGH},
  { LOW, HIGH,  LOW},
  { LOW, HIGH, HIGH},
  {HIGH,  LOW,  LOW},
  {HIGH,  LOW, HIGH},
  {HIGH, HIGH,  LOW},
  {HIGH, HIGH, HIGH}
};
int seqIdx = 0;






// -------- EXE --------

//ini
void setup() {

  //wiring
  pinMode(PIN__LED_R, OUTPUT);
  pinMode(PIN__LED_G, OUTPUT);
  pinMode(PIN__LED_B, OUTPUT);
  pinMode(PIN__BUTTON_1, INPUT_PULLUP);

  //ini state
  digitalWrite(PIN__LED_R, LOW);
  digitalWrite(PIN__LED_G, LOW);
  digitalWrite(PIN__LED_B, LOW);
}



//run
void loop() {
  if(!digitalRead(PIN__BUTTON_1)){
    seqIdx++;
    if(seqIdx >= SEQ_LEN){ seqIdx = 0; }
    digitalWrite(PIN__LED_R, seq[seqIdx][0]);
    digitalWrite(PIN__LED_G, seq[seqIdx][1]);
    digitalWrite(PIN__LED_B, seq[seqIdx][2]);
    delay(BUTTON_UNINTERACTABLE_DELAY);
  }
}
