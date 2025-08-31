int ledPins[] = {7, 8, 12, 13}; // Pins where LEDs are connected

void setup() {
  // Initialize the LED pins as output
  for (int i = 0; i < 4; i++) {
    pinMode(ledPins[i], OUTPUT);
  }

  // Initialize serial communication
  Serial.begin(9600);
}

void loop() {
  if (Serial.available() > 0) {
    char command = Serial.read();

    // Turn on/off LEDs based on the command
    if (command >= '1' && command <= '4') {
      int ledIndex = command - '1';
      digitalWrite(ledPins[ledIndex], HIGH);
    } else if (command >= '5' && command <= '8') {
      int ledIndex = command - '5';
      digitalWrite(ledPins[ledIndex], LOW);
    }
  }
}
