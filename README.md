# 🤖 NPC Steering Behaviours in Unity

This project implements **autonomous movement behaviors for an NPC** in Unity using classic **steering behaviors**.

The objective is to control a **villain (robber)** that reacts dynamically to the player (police officer), with behaviors triggered through **keyboard input**.

It is based on the template provided in:  
https://github.com/jjorgeProjects/IA_Behaviours_Template

---

## 🎯 Objective

The goal of this project is to:

- Implement different **steering behaviors** for an NPC
- Control behavior changes through **user input**
- Ensure correct interaction with the **NavMesh environment**
- Support **multiple NPC instances** working simultaneously
- Create more realistic and dynamic AI movement

---

## ⚙️ How it works

The scene contains:

- A **player-controlled police officer** (WASD controls)
- An **NPC robber** with autonomous behaviors
- A NavMesh-based environment with optional obstacles

The NPC changes its behavior depending on the **key pressed by the user**.

> ⚠️ **Important:** The keys must be **held down** for the behaviors to remain active.

---

## 🎮 Controls

- **H (Hold)** → Hide  
- **P (Hold)** → Pursue  
- **E (Hold)** → Evade  
- **R (Hold)** → Wander  
- **C (Hold)** → Complex behavior  

---

## 🧠 Implemented Behaviours

### 🌳 Hide

The NPC places **objects between itself and the player** to remain hidden.

- Uses obstacles of **different sizes**
- Ensures the NPC is **not visible** to the player
- Requires correct positioning relative to both player and environment

---

### 🏃 Pursue

The NPC predicts the player's movement and tries to **intercept** them.

- Uses **position, direction, and velocity**
- More advanced than simple following

---

### 💨 Evade

Opposite of pursue.

- The NPC predicts the player's future position  
- Moves **away from that predicted position**

---

### 🎲 Wander

The NPC moves randomly but in a **controlled and natural way**.

This is implemented using an imaginary circle:

- **Wander distance** → distance to the circle center  
- **Wander radius** → size of the circle  
- **Wander jitter** → randomness of direction  

This avoids erratic or unrealistic movement.

---

### 🧩 Complex Behaviour

This behavior combines multiple actions:

- **Pursue** → if the player is not looking  
- **Evade + Hide** → if the player can see the NPC  
- **Wander** → if both are far away  

Additionally, the NPC includes a small **decision delay**, preventing constant switching between behaviors.

---

## 👁️ Detection System

The AI behavior depends on the following functions:

- **`CanSeeTarget()`** → Checks if the NPC can see the player  
- **`CanTargetSeeMe()`** → Checks if the player can see the NPC  
- **`IsTargetInRange()`** → Checks distance between NPC and player  

These rely on **distance checks, direction vectors, and visibility logic**.

---

## 🧩 Implementation details

### 🌍 Environment

- The NPC respects the **NavMesh boundaries**
- Obstacles can be added to test behaviors like **Hide**
- A provided **sealed class (`world.cs`)** can be used to access environment data

---

### 🔁 Multiple NPCs

Once the behavior is working correctly:

- The number of NPCs is increased  
- All instances must behave correctly **simultaneously**

---

## ✅ Conclusion

This project demonstrates how to implement **steering behaviors in Unity**, allowing an NPC to move and react intelligently to the player.

It combines:
- **Prediction (Pursue / Evade)**
- **Environment awareness (Hide)**
- **Controlled randomness (Wander)**
- **Decision-making (Complex behavior)**

Resulting in a more realistic and dynamic AI system.

---
