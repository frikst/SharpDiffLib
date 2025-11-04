using System;
using System.Linq;
using Bogus;

namespace TestKniznice
{
    internal static class PersonMutator
    {
        public static void GenerateVariants(Person basePerson, Faker faker, out Person left, out Person right)
        {
            if (basePerson == null) throw new ArgumentNullException(nameof(basePerson));
            if (faker == null) faker = new Faker("en");

            left = ClonePerson(basePerson);
            right = ClonePerson(basePerson);

            left.Age = basePerson.Age + faker.Random.Int(1, 10);
            left.Email = MutateEmail(basePerson.Email, faker, variant: "left");
            left.Company = $"{basePerson.Company} (L)";
            left.Address = CloneAddress(basePerson.Address);
            left.Address.City = faker.Address.City() + " North";
            left.CreditCardNumber = MutateCardNumber(basePerson.CreditCardNumber, faker);

            right.Age = basePerson.Age + faker.Random.Int(2, 3);
            right.Email = MutateEmail(basePerson.Email, faker, variant: "right");
            right.Company = $"{basePerson.Company} (R)";
            right.Address = CloneAddress(basePerson.Address);
            right.Address.Street = faker.Address.StreetName() + " Extension";
            right.CreditCardNumber = MutateCardNumber(basePerson.CreditCardNumber, faker, changePrefix: true);
        }

        private static Person ClonePerson(Person src)
        {
            return new Person
            {
                Title = src.Title,
                FirstName = src.FirstName,
                LastName = src.LastName,
                Email = src.Email,
                Phone = src.Phone,
                Gender = src.Gender,
                Age = src.Age,
                Company = src.Company,
                JobTitle = src.JobTitle,
                CreditCardNumber = src.CreditCardNumber,
                Address = CloneAddress(src.Address)
            };
        }

        private static Address CloneAddress(Address src)
        {
            if (src == null) return new Address();
            return new Address
            {
                Street = src.Street,
                StreetNumber = src.StreetNumber,
                City = src.City,
                County = src.County,
                State = src.State,
                ZipCode = src.ZipCode,
                Country = src.Country
            };
        }

        private static string MutateEmail(string email, Faker faker, string variant)
        {
            if (string.IsNullOrWhiteSpace(email))
                return faker.Internet.Email();

            var parts = email.Split('@');
            if (parts.Length != 2)
                return faker.Internet.Email();

            var local = parts[0];
            var domain = parts[1];

            if (variant == "left")
            {
                local = local + "." + faker.Random.AlphaNumeric(2);
            }
            else
            {
                domain = faker.Internet.DomainName();
            }

            return $"{local}@{domain}";
        }

        private static string MutateCardNumber(string card, Faker faker, bool changePrefix = false)
        {
            if (string.IsNullOrWhiteSpace(card))
                return faker.Finance.CreditCardNumber();

            var digits = card.Where(char.IsDigit).ToArray();
            if (digits.Length < 4)
                return faker.Finance.CreditCardNumber();

            var prefix = new string(digits.Take(digits.Length - 4).ToArray());
            var suffix = faker.Random.Int(0, 9999).ToString("D4");

            if (changePrefix)
            {
                if (prefix.Length > 0)
                {
                    var last = prefix.Last();
                    var newLast = (char)(((last - '0' + faker.Random.Int(1, 8)) % 10) + '0');
                    prefix = prefix.Substring(0, prefix.Length - 1) + newLast;
                }
                else
                {
                    prefix = faker.Random.Int(1000, 9999).ToString();
                }
            }

            return prefix + suffix;
        }
    }
}