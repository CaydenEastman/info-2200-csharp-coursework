#!/usr/bin/env python3
'''
Name: Cayden Eastman
Class: INFO 2200
Section:x01
Professor: Say
Date: 1/6/2026
Participation or Assignment #: 1

By submitting this assignment, I declare that the source code contained in this assignment was written solely by me,
unless specifically provided in the assignment. I attest that no part of this assignment, in whole or in part,
was directly created by Generative AI, unless explicitly stated in the assignment instructions,
nor obtained from a subscription service. I understand that copying any source code, in whole or in part,
unless specifically provided in the assignment, constitutes cheating,
and that I will receive a zero on this project if I am found in violation of this policy.
'''

#This program gives the name of a capital city when a state is given.
def main(): # main function definition
    '''
    Takes user input for a state name and returns the capital city. 
    Searches from statecapts.txt file and stores into local dictionary for lookup.
    Continues until user inputs 'x' to exit.
    '''
    print("Welcome to Cayden's State Capital Lookup App\n") # welcome message
    while True: # infinite loop for continuous user input
        input_state = input("Enter the name of a state and I will return the capital (x to exit): ").title() # user input for state name
        
        if input_state.lower() == 'x': # exit condition
            print("Exiting the program. Goodbye!\n") # exit message
            break # break out of loop to end program

        with open ("statecaps.txt", "r") as file: # open file containing state-capital pairs
            state_capitals = {} # initialize empty dictionary
            for line in file: # read each line in the file
                state, capital = line.strip().split(",") # split line into state and capital
                state_capitals[state] = capital # store in dictionary

            capital = state_capitals.get(input_state) # lookup capital by state name

            if capital: # if capital found
                print(f"The capital of {input_state} is {capital}.\n") # print capital
            else: # if state not found
                print(f"Could not find '{input_state}' in the database.\n") # print not found message
 
if __name__ == "__main__":# main function call
    main()