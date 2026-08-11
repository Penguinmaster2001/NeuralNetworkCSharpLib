
# Neural Network Library

A simple framework for training and sampling small neural networks. Used as a starting point for other projects.

## Overview

### Motivation

I've wanted to experiment with NNs for a long time. I have a list of project ideas based around them, such as training an AI to fly a plane in my flight sim.

### Goals

- Trainable NN
- Different activation functions
- Simple examples for demonstration
- Performance

### Description

The library contains several modules.

- MathUtils
  
  Tools and data structures required for NN like Matrices, Vectors, and statistical helpers.

- NeuralNetworkExamples
  
  A collection of runnable examples to demonstrate training and other uses for NNs.

- NeuralNetworks
  
  This contains interfaces and the actual implementations for NNs.

I use this library as a base for other projects, including an evolution simulator.

## Usage

```bash
% cd src/NeuralNetworkExamples
% dotnet build
% ./bin/Debug/net9.0/NeuralNetworkExamples
% ./bin/Debug/net9.0/NeuralNetworkExamples xor -e 100 -r 0.1
input: [0, 0]   expected output: [0]    output: [5.3703785E-05]
input: [0, 1]   expected output: [1]    output: [0.9944229]
input: [1, 0]   expected output: [1]    output: [0.99440527]
input: [1, 1]   expected output: [0]    output: [-0.0054190224]
```

## Features

| name | status |
|-|-|
| example framework | in progress |
| xor example | done |
| Neural Network implementation | done |

## Built With

- C#

> Anthony Cieri [anthony.cieri@hotmail.com](mailto:anthony.cieri@hotmail.com) [anthonycieri.com](https://anthonycieri.com)
