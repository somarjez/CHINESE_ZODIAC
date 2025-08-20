namespace ZodiacSign1
{
    public partial class Form1 : Form
    {
        private int year = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void TxtBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void EnterBtn_Click(object sender, EventArgs e)
        {
            year = int.Parse(TxtBox.Text);

            if (year % 12 == 0)
            {
                pictureBox1.Image = new Bitmap("C:\\Users\\User1\\Source\\Repos\\ZodiacSign1\\ZodiacSign1\\Images\\Monkey.png");
                string message = "The Monkey is born under the sign of fantasy. He is imaginative, inquisitive and loves to keep an eye on everything that is going on around him. He is never backward in offering advice or trying to sort out the problems of others.\r\n\r\nThe Monkey is intelligent, well-read and always eager to learn. He has an extremely good memory and there are many Monkeys who have made particularly good linguists.";
                string title = "Year of the Monkey";
                MessageBox.Show(message, title);
            }
            else if (year % 12 == 1)
            {
                pictureBox1.Image = new Bitmap("C:\\Users\\User1\\Source\\Repos\\ZodiacSign1\\ZodiacSign1\\Images\\Rooster.png");
                string message = "The Rooster is born under the sign of candour. He has a flamboyant and colourful personality and is meticulous in all that he does. He is an excellent organiser and wherever possible, likes to plan his various activities well in advance.\r\n\r\nThe Rooster is usually very dignified in his manner and conducts himself with an air of confidence and authority. He is adept at handling financial matters and, as with most things, he organises his financial affairs with considerable skill.";
                string title = "Year of the Rooster";
                MessageBox.Show(message, title);
            }
            else if (year % 12 == 2)
            {
                pictureBox1.Image = new Bitmap("C:\\Users\\User1\\Source\\Repos\\ZodiacSign1\\ZodiacSign1\\Images\\Dog.png");
                string message = "The Dog is born under the signs of loyalty and anxiety. He usually holds very firm views and beliefs and is the champion of good causes. He hates any sort of injustice or unfair treatment and will do all in his power to help those less fortunate than himself.\r\n\r\nThe Dog instills confidence wherever he goes and there are many who admire him for his integrity and resolute manner. He is a very good judge of character and he can often form an accurate impression of someone very shortly after meeting them.";
                string title = "Year of the Dog";
                MessageBox.Show(message, title);
            }
            else if (year % 12 == 3)
            {
                pictureBox1.Image = new Bitmap("C:\\Users\\User1\\Source\\Repos\\ZodiacSign1\\ZodiacSign1\\Images\\Pig.png");
                string message = "The Pig is born under the sign of honesty. He has a kind and understanding nature and is well known for his abilities as a peace-maker. He hates any sort of discord or unpleasantness and will do all in his power to sort out differences or opinion or bring opposing factions together.\r\n\r\nHe is an excellent conversationalist and speaks truthfully and to the point. He dislikes any form of falsehood or hypocrisy and is a firm believer in justice and the maintenance of law and order. In spite of these beliefs however, the Pig is reasonably tolerant and often prepared to forgive others for their wrongs. He rarely harbours grudges and is never vindictive.\r\n\r\nThe Pig is usually very popular. He enjoys other people's company and likes to be involved in joint or group activities. He will be a loyal member of any club or society and can be relied upon to lend a helping hand at functions. ";
                string title = "Year of the Pig";
                MessageBox.Show(message, title);
            }
            else if (year % 12 == 4)
            {
                pictureBox1.Image = new Bitmap("C:\\Users\\User1\\Source\\Repos\\ZodiacSign1\\ZodiacSign1\\Images\\Rat.png");
                string message = "The Rat is the first Sign of the Chinese Zodiac and is born under the sign of charm. He is intelligent, popular, and loves attending parties and large social gatherings. He has a good understanding of human nature and his advice and opinions are often sought.\r\n\r\nThe Rat is a hard and diligent worker. He is also very imaginative and is never short of ideas. However, he does sometimes lack the confidence to promote his ideas as much as he should and this can often prevent him from securing the recognition and credit he so often deserves. ";
                string title = "Year of the Rat";
                MessageBox.Show(message, title);
            }
            else if (year % 12 == 5)
            {
                pictureBox1.Image = new Bitmap("C:\\Users\\User1\\Source\\Repos\\ZodiacSign1\\ZodiacSign1\\Images\\Ox.png");
                string message = "The Ox is born under the signs of equilibrium and tenacity. He is a hard and conscientious worker and sets about everything he does in a resolute, methodical and determined manner. He has considerable leadership qualities and is often admired for his tough and uncompromising nature. He knows what he wants to achieve in life and, as far as possible, will not be deflected from his ultimate objective.\r\n\r\nThe Ox tends to have a calm and tranquil nature, but if something angers him or he feels that someone has let him down, he can have a fearsome temper. He can also be stubborn and obstinate and this can lead him into conflict with others. ";
                string title = "Year of the Ox";
                MessageBox.Show(message, title);
            }
            else if (year % 12 == 6)
            {
                pictureBox1.Image = new Bitmap("C:\\Users\\User1\\Source\\Repos\\ZodiacSign1\\ZodiacSign1\\Images\\Tiger.png");
                string message = "The Tiger is born under the sign of courage. He is a charismatic figure and usually holds very firm views and beliefs. He is strong willed and determined, and sets about most of the things he does with a tremendous energy and enthusiasm.\r\n\r\nThe Tiger adores challenges and he loves to get involved in anything which he thinks has an exciting future or which catches his imagination. He is prepared to take risks and does not like to be bound either by convention or the dictates of others. ";
                string title = "Year of the Tiger";
                MessageBox.Show(message, title);
            }
            else if (year % 12 == 7)
            {
                pictureBox1.Image = new Bitmap("C:\\Users\\User1\\Source\\Repos\\ZodiacSign1\\ZodiacSign1\\Images\\Rabbit.png");
                string message = "The Rabbit is born under the signs of virtue and prudence. He is intelligent, well mannered, and prefers a quiet and peaceful existence.\r\n\r\nThe Rabbit is conscientious in most of the things he does and, because of his methodical and ever-watchful nature, he can often do well in his chosen profession. He makes a good diplomat, lawyer, shop keeper, administrator or priest. ";
                string title = "Year of the Rabbit";
                MessageBox.Show(message, title);
            }
            else if (year % 12 == 8)
            {
                pictureBox1.Image = new Bitmap("C:\\Users\\User1\\Source\\Repos\\ZodiacSign1\\ZodiacSign1\\Images\\Dragon.png");
                string message = "The Dragon is born under the sign of luck. He is a proud and lively character and has a tremendous amount of self-confidence. He is also highly intelligent and very quick to take advantage of any opportunities that occur and will do well in practically anything which he attempts.\r\n\r\nHe does not suffer fools gladly and will be quick to criticize anyone or anything that displeases him. He is not renowned for being either tactful or diplomatic in his criticism however he often takes people at their word and can occasionally be rather gullible.\r\n\r\nThe Dragon is usually very outgoing and is particularly adept at attracting attention and publicity. His views and opinions are very highly valued and he invariably has something interesting and sometimes controversial to say. ";
                string title = "Year of the Dragon";
                MessageBox.Show(message, title);
            }

            else if (year % 12 == 9)
            {
                pictureBox1.Image = new Bitmap("C:\\Users\\User1\\Source\\Repos\\ZodiacSign1\\ZodiacSign1\\Images\\Snake.png");
                string message = "Snakes are the emblem of cunning and evil. They are revered owing to their supernatural power. The Snake is born under the sign of wisdom. He is highly intelligent and his mind is forever active. He is always planning and always looking for ways in which he can use his considerable skills. He is a deep thinker and likes to meditate and reflect.\r\n\r\nMost Snakes are financially secure provided they don't gamble - they have the distinction of being the worst gambler in the Chinese Zodiac. He can occasionally be ruthless in order to achieve his aims. He cannot bear failure and is a very bad loser.";
                string title = "Year of the Snake";
                MessageBox.Show(message, title);
            }

            else if (year % 12 == 10)
            {
                pictureBox1.Image = new Bitmap("C:\\Users\\User1\\Source\\Repos\\ZodiacSign1\\ZodiacSign1\\Images\\Horse.png");
                string message = "The Horse is born under the signs of elegance and ardour. He has a most engaging and charming manner and is usually very popular. He loves meeting people and likes attending parties and other large social gatherings.\r\n\r\nHe has many interests and involves himself in a wide variety of activities. He can, however, get involved in so much that he can often waste his energies on projects which he never has time to complete. He also has a tendency to change his interests rather frequently and will often get caught up with the latest craze or in thing until something better or more exciting turns up.";
                string title = "Year of the Horse";
                MessageBox.Show(message, title);
            }

            else if (year % 12 == 11)
            {
                pictureBox1.Image = new Bitmap("C:\\Users\\User1\\Source\\Repos\\ZodiacSign1\\ZodiacSign1\\Images\\Sheep.png");
                string message = "The Goat is thought to be the most artistic sign of the zodiac, perhaps because this is a very creative sign.\r\n\r\nThe Goat is artistically talented and has a great sense of fashion. As such, many Goats become designers or painters, or go into the kind of profession where they can make the most of their gifts for creating beautiful things.\r\n\r\nGoats are considerate creatures - they think before acting, and try not to hurt anyone's feelings. If it ever happens that the Goat person causes unforeseen problems, it is very likely that he will step forward to rectify the situation. Sympathy is very important to Goats as is the approval of people they respect. However, they sometimes require too much attention and impose too much on those who are close to them.";
                string title = "Year of the Sheep or Goat";
                MessageBox.Show(message, title);
            }
        }

        private void ClearBtn_Click(object sender, EventArgs e)
        {
            TxtBox.Clear();
            pictureBox1.Image = null;
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }
    }
}