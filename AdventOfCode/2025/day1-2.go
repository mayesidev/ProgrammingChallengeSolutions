package main

import (
	"bufio"
	"fmt"
	"log"
	"os"
	"strconv"
)

// This is an incomplete solution for Day1 Part2, built on Day1 Part1, that was not working as intended.
func solveD1P2() {
	// Open file, handle errors, close when done
	file, err := os.Open("input.txt")
	if err != nil {
		log.Fatal(err)
	}
	defer file.Close()

	dial := 50
	zeroCount := 0
	line := 1

	// Scan line by line
	scanner := bufio.NewScanner(file)
	for scanner.Scan() {
		fmt.Print("Line: ", line, "- ")
		line++
		newDial, newZero := d1p2(dial, zeroCount, scanner.Text())
		dial = newDial
		zeroCount = newZero
	}

	fmt.Println("zeroCount: ", zeroCount)

	// Handle scanner errors
	if err := scanner.Err(); err != nil {
		log.Fatal(err)
	}
}

func d1p2(startPos int, zeroCount int, input string) (int, int) {
	max := 100
	rolloverCount := zeroCount
	dial := startPos
	dir := input[0]
	amt, err := strconv.Atoi(input[1:])
	if err != nil {
		log.Fatal(err)
	}

	if dir == 'L' {
		dial -= amt
		if dial < 0 {
			dial = max + dial%max
		}
		// if spinning left, and moving more than is on the dial, assume at least 1 rollover
		if amt >= startPos && startPos != 0 {
			rolloverTimes := (amt / max)
			rolloverCount += rolloverTimes
			if rolloverTimes < 1 || dial == 0 || dial%max == 0 {
				rolloverCount++
			}
		}
	} else {
		dial += amt
		// if spinning right, and moving more than is remaining on the dial, assume at least 1 rollover
		if amt >= max-startPos {
			// rolloverTimes :=
			rolloverCount += (dial / max)
		}
	}

	fmt.Println(startPos, string(dir)+strconv.Itoa(amt), "\t=", dial, "\t%99=", dial%max, "\textra: ", (amt / max), "\tcycleCount: ", rolloverCount)

	return dial % max, rolloverCount
}
