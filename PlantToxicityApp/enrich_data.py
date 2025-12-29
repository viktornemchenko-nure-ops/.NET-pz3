import csv
import os

base_dir = os.path.dirname(os.path.abspath(__file__))
input_file = os.path.join(base_dir, '..', 'DogsCatsHorses_aspca_toxic_plant_list.csv')
output_file = os.path.join(base_dir, 'PlantData_Enriched.csv')

symptoms_map = {
    "aloe": "Vomiting, depression, diarrhea, anorexia, tremors, change in urine color.",
    "sago palm": "Vomiting, melena, icterus, increased thirst, hemorrhagic gastroenteritis, liver failure.",
    "lily": "Vomiting, inappetence, lethargy, kidney failure, death.",
    "onion": "Vomiting, breakdown of red blood cells, blood in urine, weakness, high heart rate, panting.",
    "garlic": "Vomiting, breakdown of red blood cells, blood in urine, weakness, high heart rate, panting.",
    "tulip": "Vomiting, depression, diarrhea, hypersalivation.",
    "daffodil": "Vomiting, salivation, diarrhea; large ingestions cause convulsions, low blood pressure, tremors and cardiac arrhythmias.",
    "azalea": "Vomiting, diarrhea, hypersalivation, weakness, coma, hypotension, CNS depression, cardiovascular collapse and death.",
    "rhododendron": "Vomiting, diarrhea, hypersalivation, weakness, coma, hypotension, CNS depression, cardiovascular collapse and death.",
    "oleander": "Arrhythmias, vomiting, diarrhea, tremors, death.",
    "castor bean": "Vomiting, diarrhea, abdominal pain, loss of appetite, severe thirst, weakness, trembling, incoordination, coma, death.",
    "cyclamen": "Salivation, vomiting, diarrhea; large ingestions can cause heart rhythm abnormalities, seizures, death.",
    "chrysanthemum": "Vomiting, diarrhea, hypersalivation, incoordination, dermatitis."
}

toxic_principles_map = {
    "aloe": "Anthraquinone glycosides",
    "sago palm": "Cycasin",
    "lily": "Unknown",
    "onion": "N-propyl disulfide",
    "garlic": "N-propyl disulfide",
    "tulip": "Tulipalin A and B",
    "daffodil": "Lycorine and other alkaloids",
    "azalea": "Grayantoxins",
    "rhododendron": "Grayantoxins",
    "oleander": "Cardiac glycosides",
    "castor bean": "Ricin",
    "cyclamen": "Terpenoid saponins",
    "chrysanthemum": "Pyrethrins"
}

with open(input_file, mode='r', encoding='utf-8') as csv_in:
    reader = csv.DictReader(csv_in)
    fieldnames = reader.fieldnames + ['Symptoms', 'Toxic_Principle']
    
    with open(output_file, mode='w', encoding='utf-8', newline='') as csv_out:
        writer = csv.DictWriter(csv_out, fieldnames=fieldnames)
        writer.writeheader()
        
        for row in reader:
            name_lower = row['Name'].lower()
            symptoms = "None expected" if row['Toxicity_Dog'] == 'non-toxic' and row['Toxicity_Cat'] == 'non-toxic' else "Information not available"
            principle = "None" if row['Toxicity_Dog'] == 'non-toxic' and row['Toxicity_Cat'] == 'non-toxic' else "Information not available"
            
            for key in symptoms_map:
                if key in name_lower:
                    symptoms = symptoms_map[key]
                    principle = toxic_principles_map[key]
                    break
            
            row['Symptoms'] = symptoms
            row['Toxic_Principle'] = principle
            writer.writerow(row)

print(f"Enriched dataset saved to {output_file}")
